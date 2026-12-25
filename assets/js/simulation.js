/**
 * QueueSense - Simulation Engine & Mathematical Formulations
 */

class SimulationEngine {
  constructor(storeInstance) {
    this.store = storeInstance;
    this.autoSimInterval = null;
    this.isSimRunning = false;
    this.tickSeconds = 10;
  }

  // --- FORMULA 1: DYNAMIC WAITING TIME ---
  // Waiting People * Avg Service Time / Active Counters
  calculateWaitTime(waitingPeople, avgServiceMinutes = 6, activeCounters = 3) {
    const safeCounters = Math.max(1, parseInt(activeCounters, 10) || 1);
    const safeWaiting = Math.max(0, parseInt(waitingPeople, 10) || 0);
    const safeAvgTime = Math.max(1, parseInt(avgServiceMinutes, 10) || 6);

    const estWait = Math.round((safeWaiting * safeAvgTime) / safeCounters);
    return estWait;
  }

  // --- FORMULA 2: CROWD STATUS & PERCENTAGE ---
  // 0-10 = LOW, 11-25 = MODERATE, 26+ = HIGH
  getCrowdStatus(occupancy, maxCapacity = 40) {
    const occ = Math.max(0, parseInt(occupancy, 10) || 0);
    const cap = Math.max(1, parseInt(maxCapacity, 10) || 40);
    const percentage = Math.min(100, Math.round((occ / cap) * 100));

    if (occ <= 10) {
      return {
        level: 'low',
        label: 'Low',
        emoji: '●',
        badgeClass: 'badge-crowd-low',
        pulseClass: 'pulse-dot-low',
        color: '#16A34A',
        bgLight: '#DCFCE7',
        percentage,
        occupancy: occ,
        capacity: cap
      };
    } else if (occ <= 25) {
      return {
        level: 'moderate',
        label: 'Moderate',
        emoji: '●',
        badgeClass: 'badge-crowd-moderate',
        pulseClass: 'pulse-dot-moderate',
        color: '#F59E0B',
        bgLight: '#FEF3C7',
        percentage,
        occupancy: occ,
        capacity: cap
      };
    } else {
      return {
        level: 'high',
        label: 'High',
        emoji: '●',
        badgeClass: 'badge-crowd-high',
        pulseClass: 'pulse-dot-high',
        color: '#DC2626',
        bgLight: '#FEE2E2',
        percentage,
        occupancy: occ,
        capacity: cap
      };
    }
  }

  // --- FORMULA 3: BEST TIME PREDICTION ---
  getBestTimePrediction(hourlyData) {
    if (!hourlyData || hourlyData.length === 0) {
      return {
        timeRange: '2:00 PM – 4:00 PM',
        expectedWait: '10–15 minutes',
        message: 'Usually less crowded during afternoon hours.'
      };
    }

    const bestSlots = hourlyData.filter(d => d.isBest || d.crowd === 'low');
    if (bestSlots.length > 0) {
      const first = bestSlots[0];
      return {
        timeRange: first.time + ' – ' + (bestSlots[1] ? bestSlots[1].time : '4:00 PM'),
        expectedWait: first.waitMin + '–' + (first.waitMin + 5) + ' minutes',
        message: 'Usually 60% less crowded during this time window.'
      };
    }

    return {
      timeRange: '2:00 PM – 4:00 PM',
      expectedWait: '10–15 minutes',
      message: 'Based on historical queue trends and active counter rosters.'
    };
  }

  // --- FORMULA 4: MULTI-BUSINESS SMART COMPARISON ---
  compareVenues(venueIds = []) {
    const all = this.store.getAllBusinesses();
    let venuesToCompare = venueIds.length > 0
      ? all.filter(v => venueIds.includes(v.id))
      : all.filter(v => v.category === 'hospital').slice(0, 3);

    if (venuesToCompare.length === 0) venuesToCompare = all.slice(0, 3);

    const scored = venuesToCompare.map(b => {
      const waiting = b.queue.filter(t => t.status === 'waiting').length;
      const waitTime = this.calculateWaitTime(waiting, b.avgServiceTimeMinutes, b.activeCounters);
      const crowd = this.getCrowdStatus(b.currentOccupancy, b.maxCapacity);
      
      // Algorithm score calculation
      let score = (b.rating * 20) - (waitTime * 0.6) - (b.distanceKm * 6);
      if (crowd.level === 'high') score -= 20;
      if (crowd.level === 'low') score += 15;

      return {
        ...b,
        calculatedWait: waitTime,
        crowdMeta: crowd,
        score
      };
    });

    scored.sort((a, b) => b.score - a.score);
    const recommendedId = scored[0].id;

    return {
      venues: scored,
      recommendedId,
      recommendedVenue: scored[0],
      rationale: `${scored[0].name} provides the best balance of waiting time (${scored[0].calculatedWait} min), proximity (${scored[0].distanceKm} km), and rating (⭐ ${scored[0].rating}).`
    };
  }

  // --- SYNTHESIZED WEB AUDIO ALERT TONE ---
  playQueueChime(type = 'call') {
    try {
      const AudioContext = window.AudioContext || window.webkitAudioContext;
      if (!AudioContext) return;
      const ctx = new AudioContext();

      const osc = ctx.createOscillator();
      const gain = ctx.createGain();
      osc.connect(gain);
      gain.connect(ctx.destination);

      if (type === 'call') {
        // Two-tone chime (Ding-Dong)
        osc.type = 'sine';
        osc.frequency.setValueAtTime(587.33, ctx.currentTime); // D5
        osc.frequency.setValueAtTime(880.00, ctx.currentTime + 0.15); // A5
        gain.gain.setValueAtTime(0.15, ctx.currentTime);
        gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 0.8);
        osc.start(ctx.currentTime);
        osc.stop(ctx.currentTime + 0.8);
      } else {
        // Soft success tone
        osc.type = 'sine';
        osc.frequency.setValueAtTime(523.25, ctx.currentTime); // C5
        osc.frequency.setValueAtTime(659.25, ctx.currentTime + 0.1); // E5
        osc.frequency.setValueAtTime(783.99, ctx.currentTime + 0.2); // G5
        gain.gain.setValueAtTime(0.12, ctx.currentTime);
        gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + 0.6);
        osc.start(ctx.currentTime);
        osc.stop(ctx.currentTime + 0.6);
      }
    } catch (e) {
      // Audio not permitted or supported without user interaction
    }
  }

  // --- AUTOMATED LIVE SIMULATION CONTROLLER ---
  startAutoSimulation() {
    if (this.isSimRunning) return;
    this.isSimRunning = true;

    this.autoSimInterval = setInterval(() => {
      this.stepSimulationTick();
    }, this.tickSeconds * 1000);

    this.store.emit('sim:state_changed', { isRunning: true });
  }

  stopAutoSimulation() {
    if (this.autoSimInterval) {
      clearInterval(this.autoSimInterval);
      this.autoSimInterval = null;
    }
    this.isSimRunning = false;
    this.store.emit('sim:state_changed', { isRunning: false });
  }

  stepSimulationTick() {
    // Pick active business (default: City Care Hospital)
    const biz = this.store.getBusiness('city-care-hospital');
    if (!biz) return;

    // 60% probability of serving next customer
    const waitingTokens = biz.queue.filter(t => t.status === 'waiting');
    if (waitingTokens.length > 2) {
      this.store.callNextToken('city-care-hospital', 'c1');
    } else {
      // 40% probability of new walk-in joining
      const mockNames = ['Liam Wilson', 'Amara Chen', 'Mateo Silva', 'Ananya Roy', 'Zack Taylor'];
      const randomName = mockNames[Math.floor(Math.random() * mockNames.length)];
      this.store.addWalkInToken('city-care-hospital', 'General Consultation', randomName);
    }
  }
}

// Global Simulation Engine Instance
const simulation = new SimulationEngine(store);
