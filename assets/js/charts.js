/**
 * QueueSense - Chart.js Visualizations & Dashboard Analytics
 */

const QSCharts = {
  theme: {
    primary: '#2563EB',
    primaryLight: 'rgba(37, 99, 235, 0.12)',
    teal: '#14B8A6',
    tealLight: 'rgba(20, 184, 166, 0.15)',
    amber: '#F59E0B',
    amberLight: 'rgba(245, 158, 11, 0.15)',
    rose: '#DC2626',
    gridColor: 'rgba(226, 232, 240, 0.6)',
    textColor: '#64748B',
    titleColor: '#0F172A'
  },

  // Hourly Wait Time Trend (Line Chart with gradient)
  renderHourlyWaitChart(canvasId, hourlyData) {
    const ctx = document.getElementById(canvasId);
    if (!ctx) return null;

    const labels = hourlyData.map(d => d.time);
    const data = hourlyData.map(d => d.waitMin);

    return new Chart(ctx, {
      type: 'line',
      data: {
        labels: labels,
        datasets: [{
          label: 'Estimated Wait (Minutes)',
          data: data,
          borderColor: this.theme.primary,
          borderWidth: 3,
          backgroundColor: this.theme.primaryLight,
          fill: true,
          tension: 0.4,
          pointBackgroundColor: labels.map((l, i) => hourlyData[i].isBest ? '#16A34A' : hourlyData[i].isPeak ? '#DC2626' : this.theme.primary),
          pointBorderColor: '#FFFFFF',
          pointBorderWidth: 2,
          pointRadius: labels.map((l, i) => (hourlyData[i].isBest || hourlyData[i].isPeak) ? 7 : 4),
          pointHoverRadius: 8
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: false },
          tooltip: {
            backgroundColor: '#0F172A',
            titleFont: { family: 'Inter', size: 12, weight: 'bold' },
            bodyFont: { family: 'Inter', size: 12 },
            padding: 10,
            cornerRadius: 8,
            callbacks: {
              label: (context) => {
                const item = hourlyData[context.dataIndex];
                let extra = '';
                if (item.isBest) extra = ' ✨ BEST TIME';
                if (item.isPeak) extra = ' ⚠️ PEAK RUSH';
                return ` ${context.parsed.y} mins wait${extra}`;
              }
            }
          }
        },
        scales: {
          x: {
            grid: { display: false },
            ticks: { color: this.theme.textColor, font: { family: 'Inter', size: 11 } }
          },
          y: {
            grid: { color: this.theme.gridColor },
            ticks: { color: this.theme.textColor, font: { family: 'Inter', size: 11 }, callback: (v) => v + 'm' },
            suggestedMin: 0
          }
        }
      }
    });
  },

  // Daily Visitor Traffic Bar Chart
  renderVisitorsChart(canvasId, filter = '7days') {
    const ctx = document.getElementById(canvasId);
    if (!ctx) return null;

    const days = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];
    const visitors = [124, 142, 168, 155, 210, 195, 146];

    return new Chart(ctx, {
      type: 'bar',
      data: {
        labels: days,
        datasets: [{
          label: 'Total Visitors Served',
          data: visitors,
          backgroundColor: visitors.map(v => v > 180 ? this.theme.primary : this.theme.teal),
          borderRadius: 8,
          borderSkipped: false
        }]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: false },
          tooltip: {
            backgroundColor: '#0F172A',
            padding: 10,
            cornerRadius: 8,
            callbacks: {
              label: (c) => ` ${c.parsed.y} customers served`
            }
          }
        },
        scales: {
          x: {
            grid: { display: false },
            ticks: { color: this.theme.textColor, font: { family: 'Inter', size: 11 } }
          },
          y: {
            grid: { color: this.theme.gridColor },
            ticks: { color: this.theme.textColor, font: { family: 'Inter', size: 11 } },
            suggestedMin: 0
          }
        }
      }
    });
  },

  // Counter Efficiency / Speed Chart
  renderCounterPerformanceChart(canvasId) {
    const ctx = document.getElementById(canvasId);
    if (!ctx) return null;

    return new Chart(ctx, {
      type: 'bar',
      data: {
        labels: ['Counter 1 (Dr. Patel)', 'Counter 2 (Dr. Shah)', 'Counter 3 (Billing)', 'Counter 4 (Express)'],
        datasets: [{
          label: 'Avg Service Time (mins)',
          data: [5.2, 11.4, 3.8, 4.5],
          backgroundColor: ['#2563EB', '#14B8A6', '#8B5CF6', '#F59E0B'],
          borderRadius: 6
        }]
      },
      options: {
        indexAxis: 'y',
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { display: false },
          tooltip: {
            backgroundColor: '#0F172A',
            padding: 10,
            cornerRadius: 8,
            callbacks: { label: (c) => ` Avg ${c.parsed.x} mins / customer` }
          }
        },
        scales: {
          x: {
            grid: { color: this.theme.gridColor },
            ticks: { color: this.theme.textColor, callback: (v) => v + 'm' }
          },
          y: {
            grid: { display: false },
            ticks: { color: this.theme.textColor, font: { family: 'Inter', size: 11 } }
          }
        }
      }
    });
  },

  // Admin Growth Overview Chart
  renderAdminGrowthChart(canvasId) {
    const ctx = document.getElementById(canvasId);
    if (!ctx) return null;

    const months = ['Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug'];
    return new Chart(ctx, {
      type: 'line',
      data: {
        labels: months,
        datasets: [
          {
            label: 'Users Registered',
            data: [980, 1250, 1600, 1920, 2200, 2450],
            borderColor: '#2563EB',
            backgroundColor: 'rgba(37, 99, 235, 0.1)',
            fill: true,
            tension: 0.35,
            borderWidth: 2.5
          },
          {
            label: 'Active Businesses',
            data: [45, 72, 110, 140, 165, 186],
            borderColor: '#14B8A6',
            backgroundColor: 'transparent',
            tension: 0.35,
            borderWidth: 2.5
          }
        ]
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        plugins: {
          legend: { position: 'top', labels: { font: { family: 'Inter', size: 12 } } },
          tooltip: { backgroundColor: '#0F172A', padding: 10, cornerRadius: 8 }
        },
        scales: {
          x: { grid: { display: false }, ticks: { color: this.theme.textColor } },
          y: { grid: { color: this.theme.gridColor }, ticks: { color: this.theme.textColor } }
        }
      }
    });
  }
};
