/**
 * QueueSense - Centralized Reactive LocalStorage Store & State Manager
 */

class QueueSenseStore {
  constructor() {
    this.STORAGE_KEYS = {
      BUSINESSES: 'queuesense_businesses',
      CATEGORIES: 'queuesense_categories',
      USER: 'queuesense_user',
      REVIEWS: 'queuesense_reviews',
      ADMIN_STATS: 'queuesense_admin_stats',
      USERS_LIST: 'queuesense_users_list',
      COMPLAINTS: 'queuesense_complaints',
      SETTINGS: 'queuesense_settings'
    };

    this.listeners = {};
    this.init();
    this.setupStorageEventListener();
  }

  init() {
    if (!localStorage.getItem(this.STORAGE_KEYS.BUSINESSES)) {
      this.resetToDefault();
    }
  }

  resetToDefault() {
    localStorage.setItem(this.STORAGE_KEYS.BUSINESSES, JSON.stringify(INITIAL_BUSINESSES));
    localStorage.setItem(this.STORAGE_KEYS.CATEGORIES, JSON.stringify(INITIAL_CATEGORIES));
    localStorage.setItem(this.STORAGE_KEYS.USER, JSON.stringify(INITIAL_USER));
    localStorage.setItem(this.STORAGE_KEYS.REVIEWS, JSON.stringify(INITIAL_REVIEWS));
    localStorage.setItem(this.STORAGE_KEYS.ADMIN_STATS, JSON.stringify(INITIAL_ADMIN_STATS));
    
    // Additional seed datasets for Users & Complaints
    const seedUsers = [
      { id: 'usr-jenil', name: 'Jenil Patel', email: 'jenil@example.com', role: 'user', status: 'active', joined: 'Jan 15, 2026', phone: '+1 555-782-9011' },
      { id: 'usr-elena', name: 'Elena Rostova', email: 'elena.r@example.com', role: 'user', status: 'active', joined: 'Feb 10, 2026', phone: '+1 555-492-1134' },
      { id: 'usr-drpatel', name: 'Dr. Ramesh Patel', email: 'patel@citycare.org', role: 'business', status: 'active', joined: 'Dec 01, 2025', phone: '+1 555-234-5678', businessName: 'City Care Hospital' },
      { id: 'usr-admin', name: 'Platform Superadmin', email: 'admin@queuesense.io', role: 'admin', status: 'active', joined: 'Oct 01, 2025', phone: '+1 555-000-9999' },
      { id: 'usr-sarah', name: 'Sarah Jenkins', email: 'sarah.j@example.com', role: 'user', status: 'active', joined: 'Mar 02, 2026', phone: '+1 555-321-7788' },
      { id: 'usr-marcus', name: 'Marcus Vance', email: 'marcus.v@example.com', role: 'user', status: 'suspended', joined: 'Jan 28, 2026', phone: '+1 555-901-4455' }
    ];
    localStorage.setItem(this.STORAGE_KEYS.USERS_LIST, JSON.stringify(seedUsers));

    const seedComplaints = [
      { id: 'cmp-1', businessId: 'city-care-hospital', businessName: 'City Care Hospital', userName: 'Marcus Vance', issue: 'Counter 3 delayed billing process by 20 minutes.', date: 'Aug 29, 2026', status: 'Pending', priority: 'Medium' },
      { id: 'cmp-2', businessId: 'rto-central', businessName: 'RTO Central Office', userName: 'David Miller', issue: 'Token display was frozen for 15 minutes during peak hour.', date: 'Aug 27, 2026', status: 'Resolved', priority: 'High' }
    ];
    localStorage.setItem(this.STORAGE_KEYS.COMPLAINTS, JSON.stringify(seedComplaints));

    const defaultSettings = {
      lowCrowdMax: 10,
      moderateCrowdMax: 25,
      autoAdvanceSimulation: true,
      simulationIntervalSec: 8,
      soundAlerts: true,
      smsNotifications: true
    };
    localStorage.setItem(this.STORAGE_KEYS.SETTINGS, JSON.stringify(defaultSettings));

    this.emit('state:reset', null);
  }

  // --- PUB / SUB EVENT SYSTEM ---
  on(event, callback) {
    if (!this.listeners[event]) {
      this.listeners[event] = [];
    }
    this.listeners[event].push(callback);
    return () => this.off(event, callback);
  }

  off(event, callback) {
    if (!this.listeners[event]) return;
    this.listeners[event] = this.listeners[event].filter(cb => cb !== callback);
  }

  emit(event, data) {
    if (this.listeners[event]) {
      this.listeners[event].forEach(cb => {
        try { cb(data); } catch (err) { console.error('Error in event handler for', event, err); }
      });
    }
    // Also trigger generic 'change'
    if (event !== 'change' && this.listeners['change']) {
      this.listeners['change'].forEach(cb => cb({ event, data }));
    }
  }

  setupStorageEventListener() {
    window.addEventListener('storage', (e) => {
      this.emit('storage:sync', { key: e.key, newValue: e.newValue });
      this.emit('change', { source: 'cross-tab', key: e.key });
    });
  }

  // --- BUSINESS ACCESS & MUTATIONS ---
  getAllBusinesses() {
    try {
      return JSON.parse(localStorage.getItem(this.STORAGE_KEYS.BUSINESSES)) || [];
    } catch {
      return [];
    }
  }

  getBusiness(id) {
    const list = this.getAllBusinesses();
    return list.find(b => b.id === id) || null;
  }

  saveBusinesses(list) {
    localStorage.setItem(this.STORAGE_KEYS.BUSINESSES, JSON.stringify(list));
    this.emit('businesses:updated', list);
  }

  updateBusiness(id, updates) {
    const list = this.getAllBusinesses();
    const index = list.findIndex(b => b.id === id);
    if (index !== -1) {
      list[index] = { ...list[index], ...updates };
      this.saveBusinesses(list);
      this.emit(`business:${id}:updated`, list[index]);
      this.syncUserActiveTokenIfMatch(list[index]);
      return list[index];
    }
    return null;
  }

  // --- DYNAMIC QUEUE ACTIONS ---
  callNextToken(businessId, counterId = 'c1') {
    const biz = this.getBusiness(businessId);
    if (!biz) return null;

    // Find the next waiting token
    const waitingTokens = biz.queue.filter(t => t.status === 'waiting');
    if (waitingTokens.length === 0) {
      return { success: false, message: 'No more customers in queue.' };
    }

    const nextTokenObj = waitingTokens[0];
    
    // Mark previous serving token for this counter as completed
    biz.queue.forEach(t => {
      if (t.counter === counterId && t.status === 'serving') {
        t.status = 'completed';
      }
    });

    // Update next token to serving
    nextTokenObj.status = 'serving';
    nextTokenObj.counter = counterId;
    biz.activeServingToken = nextTokenObj.token;

    // Update counter status
    const targetCounter = biz.counters.find(c => c.id === counterId || c.name === counterId);
    if (targetCounter) {
      targetCounter.servingToken = nextTokenObj.token;
      targetCounter.status = 'active';
    }

    // Recalculate occupancy & queue metrics
    const remainingWaiting = biz.queue.filter(t => t.status === 'waiting').length;
    biz.currentOccupancy = Math.max(1, remainingWaiting + biz.counters.filter(c => c.status === 'active').length);

    this.updateBusiness(businessId, biz);
    this.emit('queue:called_next', { businessId, token: nextTokenObj.token, counterId });
    
    return { success: true, token: nextTokenObj.token };
  }

  completeCurrentToken(businessId, counterId = 'c1') {
    const biz = this.getBusiness(businessId);
    if (!biz) return null;

    let completedToken = null;
    biz.queue.forEach(t => {
      if (t.status === 'serving' && (t.counter === counterId || !counterId)) {
        t.status = 'completed';
        completedToken = t.token;
      }
    });

    // Automatically call next if available
    const waitingTokens = biz.queue.filter(t => t.status === 'waiting');
    if (waitingTokens.length > 0) {
      return this.callNextToken(businessId, counterId);
    } else {
      biz.activeServingToken = null;
      const targetCounter = biz.counters.find(c => c.id === counterId);
      if (targetCounter) targetCounter.servingToken = null;
      this.updateBusiness(businessId, biz);
      this.emit('queue:completed', { businessId, token: completedToken });
      return { success: true, message: 'Current token marked completed. Queue is now empty.' };
    }
  }

  skipCurrentToken(businessId, counterId = 'c1') {
    const biz = this.getBusiness(businessId);
    if (!biz) return null;

    biz.queue.forEach(t => {
      if (t.status === 'serving' && (t.counter === counterId || !counterId)) {
        t.status = 'skipped';
      }
    });

    this.updateBusiness(businessId, biz);
    return this.callNextToken(businessId, counterId);
  }

  pauseQueue(businessId, counterId = 'c1') {
    const biz = this.getBusiness(businessId);
    if (!biz) return null;

    const counter = biz.counters.find(c => c.id === counterId);
    if (counter) {
      counter.status = counter.status === 'paused' ? 'active' : 'paused';
    }
    biz.activeCounters = biz.counters.filter(c => c.status === 'active').length;
    this.updateBusiness(businessId, biz);
    this.emit('queue:pause_toggled', { businessId, counterId, status: counter ? counter.status : 'active' });
    return biz;
  }

  addWalkInToken(businessId, serviceName = 'General Consultation', customerName = 'Walk-in Customer') {
    const biz = this.getBusiness(businessId);
    if (!biz) return null;

    const allTokenNums = biz.queue.map(t => t.token);
    const highestToken = allTokenNums.length > 0 ? Math.max(...allTokenNums) : biz.activeServingToken || 40;
    const newTokenNumber = highestToken + 1;

    const newQueueItem = {
      token: newTokenNumber,
      customerName: customerName,
      service: serviceName,
      counter: biz.counters[0] ? biz.counters[0].name : 'Counter 1',
      status: 'waiting',
      joinedTime: new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' }),
      waitTimeMin: 20
    };

    biz.queue.push(newQueueItem);
    biz.currentOccupancy = (biz.currentOccupancy || 0) + 1;
    this.updateBusiness(businessId, biz);
    this.emit('queue:token_added', { businessId, token: newTokenNumber });
    return newQueueItem;
  }

  updateOccupancy(businessId, newOccupancy) {
    const biz = this.getBusiness(businessId);
    if (!biz) return null;

    const occupancy = Math.max(0, parseInt(newOccupancy, 10) || 0);
    biz.currentOccupancy = occupancy;
    this.updateBusiness(businessId, biz);
    this.emit('occupancy:updated', { businessId, occupancy });
    return biz;
  }

  // --- USER STATE & INTERACTIONS ---
  getUser() {
    try {
      return JSON.parse(localStorage.getItem(this.STORAGE_KEYS.USER)) || INITIAL_USER;
    } catch {
      return INITIAL_USER;
    }
  }

  saveUser(user) {
    localStorage.setItem(this.STORAGE_KEYS.USER, JSON.stringify(user));
    this.emit('user:updated', user);
  }

  updateUser(updates) {
    const user = this.getUser();
    const updated = { ...user, ...updates };
    this.saveUser(updated);
    return updated;
  }

  joinQueue(businessId, serviceName = 'General Consultation', userName = 'Jenil Patel') {
    const biz = this.getBusiness(businessId);
    if (!biz) return { success: false, message: 'Business not found.' };

    const tokenItem = this.addWalkInToken(businessId, serviceName, userName);
    const user = this.getUser();

    // Calculate how many people are waiting ahead of this token
    const waitingList = biz.queue.filter(t => t.status === 'waiting' && t.token < tokenItem.token);
    const peopleAhead = waitingList.length;
    const activeCounters = Math.max(1, biz.counters.filter(c => c.status === 'active').length);
    const estWait = Math.round((peopleAhead * (biz.avgServiceTimeMinutes || 6)) / activeCounters) || 5;

    user.activeToken = {
      tokenNumber: tokenItem.token,
      businessId: biz.id,
      businessName: biz.name,
      serviceName: serviceName,
      counterAssigned: biz.counters[0] ? biz.counters[0].name : 'Counter 1',
      joinedAt: new Date().toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' }),
      initialAhead: peopleAhead,
      currentAhead: peopleAhead,
      servingToken: biz.activeServingToken || 43,
      estimatedWaitMinutes: estWait,
      status: 'waiting',
      qrCode: `QS-TKN-${tokenItem.token}-${biz.id.substring(0, 3).toUpperCase()}-2026`
    };

    user.notifications.unshift({
      id: 'n-' + Date.now(),
      title: 'Joined Queue Successfully',
      message: `You are Token #${tokenItem.token} for ${serviceName} at ${biz.name}. Expected wait: ${estWait} min.`,
      time: 'Just now',
      read: false,
      type: 'success'
    });

    this.saveUser(user);
    this.emit('user:queue_joined', user.activeToken);
    return { success: true, token: user.activeToken };
  }

  leaveActiveQueue() {
    const user = this.getUser();
    if (!user.activeToken) return;

    const biz = this.getBusiness(user.activeToken.businessId);
    if (biz) {
      biz.queue = biz.queue.filter(t => t.token !== user.activeToken.tokenNumber);
      biz.currentOccupancy = Math.max(0, (biz.currentOccupancy || 1) - 1);
      this.updateBusiness(biz.id, biz);
    }

    user.activeToken = null;
    user.notifications.unshift({
      id: 'n-' + Date.now(),
      title: 'Queue Left',
      message: 'You have left the queue.',
      time: 'Just now',
      read: false,
      type: 'info'
    });

    this.saveUser(user);
    this.emit('user:queue_left', null);
  }

  toggleFavorite(businessId) {
    const user = this.getUser();
    if (!user.favorites) user.favorites = [];
    const index = user.favorites.indexOf(businessId);
    let isFav = false;
    if (index === -1) {
      user.favorites.push(businessId);
      isFav = true;
    } else {
      user.favorites.splice(index, 1);
      isFav = false;
    }
    this.saveUser(user);
    this.emit('user:favorites_changed', { businessId, isFav });
    return isFav;
  }

  syncUserActiveTokenIfMatch(business) {
    const user = this.getUser();
    if (!user.activeToken || user.activeToken.businessId !== business.id) return;

    const myTokenNum = user.activeToken.tokenNumber;
    const tokenInBiz = business.queue.find(t => t.token === myTokenNum);

    if (tokenInBiz) {
      if (tokenInBiz.status === 'serving') {
        user.activeToken.status = 'serving';
        user.activeToken.currentAhead = 0;
        user.activeToken.estimatedWaitMinutes = 0;
        this.emit('user:token_serving', user.activeToken);
      } else if (tokenInBiz.status === 'completed') {
        user.activeToken.status = 'completed';
        // Add to history
        user.history.unshift({
          id: 'h-' + Date.now(),
          businessId: business.id,
          businessName: business.name,
          service: user.activeToken.serviceName,
          token: myTokenNum,
          date: 'Today',
          waitTime: '20 min',
          status: 'Completed',
          rated: 5
        });
        user.activeToken = null;
        this.emit('user:token_completed', null);
      } else {
        // Recalculate ahead count
        const waitingAhead = business.queue.filter(t => t.status === 'waiting' && t.token < myTokenNum).length;
        user.activeToken.currentAhead = waitingAhead;
        user.activeToken.servingToken = business.activeServingToken;
        const activeCounters = Math.max(1, business.counters.filter(c => c.status === 'active').length);
        user.activeToken.estimatedWaitMinutes = Math.round((waitingAhead * (business.avgServiceTimeMinutes || 6)) / activeCounters);
      }
    }
    this.saveUser(user);
  }

  // --- REVIEWS & COMPLAINTS ---
  getAllReviews(businessId = null) {
    const list = JSON.parse(localStorage.getItem(this.STORAGE_KEYS.REVIEWS)) || [];
    if (businessId) {
      return list.filter(r => r.businessId === businessId);
    }
    return list;
  }

  addReview(businessId, rating, comment, serviceName = 'General Consultation') {
    const reviews = this.getAllReviews();
    const user = this.getUser();
    const newRev = {
      id: 'rev-' + Date.now(),
      businessId,
      userName: user.name || 'Anonymous User',
      userAvatar: user.avatar,
      rating: parseInt(rating, 10),
      date: 'Just now',
      service: serviceName,
      comment,
      reply: null
    };
    reviews.unshift(newRev);
    localStorage.setItem(this.STORAGE_KEYS.REVIEWS, JSON.stringify(reviews));
    this.emit('review:added', newRev);
    return newRev;
  }

  replyToReview(reviewId, replyText, fromName = 'Management') {
    const reviews = this.getAllReviews();
    const rev = reviews.find(r => r.id === reviewId);
    if (rev) {
      rev.reply = {
        from: fromName,
        date: 'Just now',
        text: replyText
      };
      localStorage.setItem(this.STORAGE_KEYS.REVIEWS, JSON.stringify(reviews));
      this.emit('review:replied', rev);
      return rev;
    }
    return null;
  }

  // --- ADMIN METHODS ---
  getAdminStats() {
    return JSON.parse(localStorage.getItem(this.STORAGE_KEYS.ADMIN_STATS)) || INITIAL_ADMIN_STATS;
  }

  getUsersList() {
    return JSON.parse(localStorage.getItem(this.STORAGE_KEYS.USERS_LIST)) || [];
  }

  saveUsersList(list) {
    localStorage.setItem(this.STORAGE_KEYS.USERS_LIST, JSON.stringify(list));
    this.emit('admin:users_updated', list);
  }

  toggleUserStatus(userId) {
    const list = this.getUsersList();
    const u = list.find(user => user.id === userId);
    if (u) {
      u.status = u.status === 'active' ? 'suspended' : 'active';
      this.saveUsersList(list);
      return u;
    }
    return null;
  }

  getComplaints() {
    return JSON.parse(localStorage.getItem(this.STORAGE_KEYS.COMPLAINTS)) || [];
  }

  resolveComplaint(complaintId) {
    const list = this.getComplaints();
    const c = list.find(item => item.id === complaintId);
    if (c) {
      c.status = 'Resolved';
      localStorage.setItem(this.STORAGE_KEYS.COMPLAINTS, JSON.stringify(list));
      this.emit('admin:complaints_updated', list);
      return c;
    }
    return null;
  }

  getSettings() {
    return JSON.parse(localStorage.getItem(this.STORAGE_KEYS.SETTINGS)) || {};
  }

  saveSettings(settings) {
    localStorage.setItem(this.STORAGE_KEYS.SETTINGS, JSON.stringify(settings));
    this.emit('settings:updated', settings);
  }
}

// Global Store Instance
const store = new QueueSenseStore();
