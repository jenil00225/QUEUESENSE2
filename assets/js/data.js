/**
 * QueueSense - Mock Master Database & Initial State
 */

const INITIAL_CATEGORIES = [
  { id: 'hospital', name: 'Hospitals', icon: '🏥', count: 42, color: '#2563EB', maxCapPreset: 50 },
  { id: 'clinic', name: 'Clinics', icon: '🩺', count: 38, color: '#14B8A6', maxCapPreset: 25 },
  { id: 'salon', name: 'Hair & Salons', icon: '💇', count: 56, color: '#EC4899', maxCapPreset: 15 },
  { id: 'bank', name: 'Banks', icon: '🏦', count: 29, color: '#8B5CF6', maxCapPreset: 30 },
  { id: 'restaurant', name: 'Restaurants', icon: '🍽', count: 64, color: '#F97316', maxCapPreset: 40 },
  { id: 'government', name: 'Government Offices', icon: '🏛', count: 18, color: '#64748B', maxCapPreset: 60 },
  { id: 'service', name: 'Service Centers', icon: '🔧', count: 24, color: '#EAB308', maxCapPreset: 20 },
  { id: 'diagnostics', name: 'Diagnostic Centers', icon: '🧪', count: 31, color: '#06B6D4', maxCapPreset: 25 }
];

const INITIAL_BUSINESSES = [
  {
    id: 'city-care-hospital',
    name: 'City Care Hospital',
    tagline: 'Leading Multispeciality Healthcare & Trauma Center',
    category: 'hospital',
    categoryName: 'Hospital',
    categoryIcon: '🏥',
    rating: 4.6,
    reviewCount: 428,
    distanceKm: 1.2,
    address: '104 Healthcare Blvd, Metro Medical District',
    phone: '+1 (555) 234-5678',
    email: 'contact@citycarehospital.org',
    openHours: '08:00 AM – 09:00 PM',
    isOpen: true,
    coverImage: 'https://images.unsplash.com/photo-1587351021759-3e566b6af7cc?auto=format&fit=crop&w=1200&q=80',
    logo: '🏥',
    verified: true,
    status: 'active',
    avgServiceTimeMinutes: 6,
    maxCapacity: 40,
    currentOccupancy: 18,
    activeCounters: 3,
    activeServingToken: 43,
    services: [
      { id: 'gen-consult', name: 'General Consultation', avgTime: 6, active: true },
      { id: 'specialist', name: 'Specialist Consultation', avgTime: 12, active: true },
      { id: 'billing', name: 'Billing & Insurance Desk', avgTime: 4, active: true },
      { id: 'diagnostic', name: 'Diagnostics & Blood Test', avgTime: 5, active: true }
    ],
    counters: [
      { id: 'c1', name: 'Counter 1', staff: 'Dr. Patel (General)', serviceId: 'gen-consult', serviceName: 'General Consultation', status: 'active', servingToken: 43 },
      { id: 'c2', name: 'Counter 2', staff: 'Dr. Shah (Specialist)', serviceId: 'specialist', serviceName: 'Specialist Consultation', status: 'active', servingToken: 24 },
      { id: 'c3', name: 'Counter 3', staff: 'Front Desk Team', serviceId: 'billing', serviceName: 'Billing & Insurance', status: 'active', servingToken: 78 },
      { id: 'c4', name: 'Counter 4', staff: 'Dr. Mehta (Express)', serviceId: 'gen-consult', serviceName: 'General Consultation', status: 'paused', servingToken: null }
    ],
    queue: [
      { token: 43, customerName: 'David Miller', service: 'General Consultation', counter: 'Counter 1', status: 'serving', joinedTime: '10:15 AM', waitTimeMin: 0 },
      { token: 44, customerName: 'Sarah Jenkins', service: 'General Consultation', counter: 'Counter 1', status: 'waiting', joinedTime: '10:20 AM', waitTimeMin: 4 },
      { token: 45, customerName: 'Robert Chang', service: 'General Consultation', counter: 'Counter 1', status: 'waiting', joinedTime: '10:22 AM', waitTimeMin: 8 },
      { token: 46, customerName: 'Amina Al-Mansoor', service: 'General Consultation', counter: 'Counter 1', status: 'waiting', joinedTime: '10:25 AM', waitTimeMin: 12 },
      { token: 47, customerName: 'Liam O\'Connor', service: 'General Consultation', counter: 'Counter 1', status: 'waiting', joinedTime: '10:28 AM', waitTimeMin: 16 },
      { token: 48, customerName: 'Jenil Patel', service: 'General Consultation', counter: 'Counter 1', status: 'waiting', joinedTime: '10:30 AM', waitTimeMin: 20, isUserToken: true },
      { token: 49, customerName: 'Emma Watson', service: 'General Consultation', counter: 'Counter 1', status: 'waiting', joinedTime: '10:32 AM', waitTimeMin: 24 },
      { token: 50, customerName: 'Carlos Ramirez', service: 'General Consultation', counter: 'Counter 1', status: 'waiting', joinedTime: '10:35 AM', waitTimeMin: 28 },
      { token: 51, customerName: 'Priya Sharma', service: 'General Consultation', counter: 'Counter 1', status: 'waiting', joinedTime: '10:38 AM', waitTimeMin: 32 },
      { token: 52, customerName: 'Marcus Vance', service: 'General Consultation', counter: 'Counter 1', status: 'waiting', joinedTime: '10:40 AM', waitTimeMin: 36 }
    ],
    hourlyWaitData: [
      { time: '8 AM', waitMin: 10, crowd: 'low', level: 20 },
      { time: '9 AM', waitMin: 15, crowd: 'low', level: 30 },
      { time: '10 AM', waitMin: 28, crowd: 'moderate', level: 55 },
      { time: '11 AM', waitMin: 35, crowd: 'moderate', level: 68 },
      { time: '12 PM', waitMin: 38, crowd: 'moderate', level: 75 },
      { time: '1 PM', waitMin: 42, crowd: 'high', level: 82 },
      { time: '2 PM', waitMin: 12, crowd: 'low', level: 25, isBest: true },
      { time: '3 PM', waitMin: 14, crowd: 'low', level: 28, isBest: true },
      { time: '4 PM', waitMin: 18, crowd: 'low', level: 35 },
      { time: '5 PM', waitMin: 50, crowd: 'high', level: 92, isPeak: true },
      { time: '6 PM', waitMin: 48, crowd: 'high', level: 88, isPeak: true },
      { time: '7 PM', waitMin: 32, crowd: 'moderate', level: 60 },
      { time: '8 PM', waitMin: 18, crowd: 'low', level: 35 }
    ],
    bestTimeText: '2:00 PM – 4:00 PM',
    bestTimeExpectedWait: '10–15 minutes',
    bestTimeNote: 'Usually 60% less crowded during post-lunch hours.',
    stats: {
      todayVisitors: 146,
      completedToday: 128,
      avgWaitToday: '24 min',
      peakHour: '5:00 PM – 7:00 PM'
    }
  },
  {
    id: 'sunrise-hospital',
    name: 'Sunrise Super Speciality Hospital',
    tagline: 'Modern Cardiac & Orthopaedic Care',
    category: 'hospital',
    categoryName: 'Hospital',
    categoryIcon: '🏥',
    rating: 4.5,
    reviewCount: 310,
    distanceKm: 2.0,
    address: '450 Sunrise Ave, West End',
    phone: '+1 (555) 888-9900',
    email: 'help@sunrisehealth.org',
    openHours: '24 Hours Open',
    isOpen: true,
    coverImage: 'https://images.unsplash.com/photo-1519494026892-80bbd2d6fd0d?auto=format&fit=crop&w=1200&q=80',
    logo: '🏥',
    verified: true,
    status: 'active',
    avgServiceTimeMinutes: 6,
    maxCapacity: 45,
    currentOccupancy: 6,
    activeCounters: 3,
    activeServingToken: 19,
    services: [
      { id: 'consultation', name: 'OPD Consultation', avgTime: 6, active: true },
      { id: 'pharmacy', name: 'Express Pharmacy', avgTime: 3, active: true }
    ],
    counters: [
      { id: 'sc1', name: 'Counter 1', staff: 'Dr. Ray', serviceId: 'consultation', serviceName: 'OPD Consultation', status: 'active', servingToken: 19 },
      { id: 'sc2', name: 'Counter 2', staff: 'Dr. Nicole', serviceId: 'consultation', serviceName: 'OPD Consultation', status: 'active', servingToken: 20 },
      { id: 'sc3', name: 'Counter 3', staff: 'Staff Alex', serviceId: 'pharmacy', serviceName: 'Express Pharmacy', status: 'active', servingToken: 44 }
    ],
    queue: [
      { token: 19, customerName: 'Alice Cooper', service: 'OPD Consultation', counter: 'Counter 1', status: 'serving', joinedTime: '10:40 AM', waitTimeMin: 0 },
      { token: 20, customerName: 'Daniel Craig', service: 'OPD Consultation', counter: 'Counter 2', status: 'serving', joinedTime: '10:42 AM', waitTimeMin: 0 },
      { token: 21, customerName: 'Fiona Gallagher', service: 'OPD Consultation', counter: 'Counter 1', status: 'waiting', joinedTime: '10:45 AM', waitTimeMin: 6 },
      { token: 22, customerName: 'George Clooney', service: 'OPD Consultation', counter: 'Counter 2', status: 'waiting', joinedTime: '10:48 AM', waitTimeMin: 8 }
    ],
    hourlyWaitData: [
      { time: '9 AM', waitMin: 10, crowd: 'low' },
      { time: '11 AM', waitMin: 12, crowd: 'low', isBest: true },
      { time: '1 PM', waitMin: 22, crowd: 'moderate' },
      { time: '3 PM', waitMin: 18, crowd: 'low' },
      { time: '5 PM', waitMin: 32, crowd: 'moderate' }
    ],
    bestTimeText: '11:00 AM – 1:00 PM',
    bestTimeExpectedWait: '10–12 minutes',
    bestTimeNote: 'Fast moving queues with 3 active consultant counters.',
    stats: { todayVisitors: 89, completedToday: 83, avgWaitToday: '12 min', peakHour: '4:00 PM – 6:00 PM' }
  },
  {
    id: 'metro-care',
    name: 'Metro Care Medical Center',
    tagline: 'Downtown Comprehensive Medical Facility',
    category: 'hospital',
    categoryName: 'Hospital',
    categoryIcon: '🏥',
    rating: 4.7,
    reviewCount: 580,
    distanceKm: 0.8,
    address: '12 Downtown Plaza, Central Square',
    phone: '+1 (555) 443-1200',
    email: 'info@metrocare.com',
    openHours: '07:30 AM – 10:00 PM',
    isOpen: true,
    coverImage: 'https://images.unsplash.com/photo-1516549655169-df83a0774514?auto=format&fit=crop&w=1200&q=80',
    logo: '🏥',
    verified: true,
    status: 'active',
    avgServiceTimeMinutes: 8,
    maxCapacity: 35,
    currentOccupancy: 26,
    activeCounters: 2,
    activeServingToken: 88,
    services: [
      { id: 'walkin', name: 'General Walk-in', avgTime: 8, active: true },
      { id: 'pediatric', name: 'Pediatrics', avgTime: 10, active: true }
    ],
    counters: [
      { id: 'mc1', name: 'Counter 1', staff: 'Dr. Evans', serviceId: 'walkin', serviceName: 'General Walk-in', status: 'active', servingToken: 88 },
      { id: 'mc2', name: 'Counter 2', staff: 'Dr. Wong', serviceId: 'pediatric', serviceName: 'Pediatrics', status: 'active', servingToken: 41 }
    ],
    queue: [
      { token: 88, customerName: 'Hannah Abbott', service: 'General Walk-in', counter: 'Counter 1', status: 'serving', joinedTime: '10:05 AM', waitTimeMin: 0 },
      { token: 89, customerName: 'Ian Malcolm', service: 'General Walk-in', counter: 'Counter 1', status: 'waiting', joinedTime: '10:10 AM', waitTimeMin: 8 },
      { token: 90, customerName: 'Jessica Jones', service: 'General Walk-in', counter: 'Counter 1', status: 'waiting', joinedTime: '10:15 AM', waitTimeMin: 16 }
    ],
    hourlyWaitData: [
      { time: '9 AM', waitMin: 25, crowd: 'moderate' },
      { time: '11 AM', waitMin: 45, crowd: 'high' },
      { time: '1 PM', waitMin: 40, crowd: 'high' },
      { time: '3 PM', waitMin: 30, crowd: 'moderate' },
      { time: '5 PM', waitMin: 55, crowd: 'high', isPeak: true }
    ],
    bestTimeText: '8:00 AM – 9:30 AM',
    bestTimeExpectedWait: '15–20 minutes',
    bestTimeNote: 'High patient footfall throughout midday.',
    stats: { todayVisitors: 210, completedToday: 184, avgWaitToday: '40 min', peakHour: '11:00 AM – 2:00 PM' }
  },
  {
    id: 'looks-salon',
    name: 'Looks Luxury Unisex Salon & Spa',
    tagline: 'Premium Hair Styling, Grooming & Beauty Spa',
    category: 'salon',
    categoryName: 'Hair & Salon',
    categoryIcon: '💇',
    rating: 4.8,
    reviewCount: 215,
    distanceKm: 1.5,
    address: '88 Fashion Street, Promenade Mall',
    phone: '+1 (555) 776-3322',
    email: 'book@lookssalon.com',
    openHours: '09:00 AM – 09:00 PM',
    isOpen: true,
    coverImage: 'https://images.unsplash.com/photo-1560066984-138dadb4c035?auto=format&fit=crop&w=1200&q=80',
    logo: '💇',
    verified: true,
    status: 'active',
    avgServiceTimeMinutes: 15,
    maxCapacity: 15,
    currentOccupancy: 7,
    activeCounters: 4,
    activeServingToken: 17,
    services: [
      { id: 'haircut', name: 'Master Haircut & Beard Trim', avgTime: 20, active: true },
      { id: 'styling', name: 'Hair Spa & Color Styling', avgTime: 40, active: true },
      { id: 'facial', name: 'Hydra Glow Facial', avgTime: 30, active: true }
    ],
    counters: [
      { id: 'lc1', name: 'Styling Station 1', staff: 'Master Stylist Leo', serviceId: 'haircut', serviceName: 'Haircut', status: 'active', servingToken: 17 },
      { id: 'lc2', name: 'Styling Station 2', staff: 'Senior Stylist Mia', serviceId: 'haircut', serviceName: 'Haircut', status: 'active', servingToken: 18 },
      { id: 'lc3', name: 'Spa Room 1', staff: 'Therapist Chloe', serviceId: 'facial', serviceName: 'Hydra Glow Facial', status: 'active', servingToken: 6 },
      { id: 'lc4', name: 'Color Lounge', staff: 'Colorist Dylan', serviceId: 'styling', serviceName: 'Hair Spa & Color', status: 'active', servingToken: 9 }
    ],
    queue: [
      { token: 17, customerName: 'Nathan Drake', service: 'Master Haircut', counter: 'Styling Station 1', status: 'serving', joinedTime: '10:20 AM', waitTimeMin: 0 },
      { token: 18, customerName: 'Oliver Queen', service: 'Master Haircut', counter: 'Styling Station 2', status: 'serving', joinedTime: '10:25 AM', waitTimeMin: 0 },
      { token: 19, customerName: 'Peter Parker', service: 'Master Haircut', counter: 'Styling Station 1', status: 'waiting', joinedTime: '10:35 AM', waitTimeMin: 15 },
      { token: 20, customerName: 'Quinn Fabray', service: 'Master Haircut', counter: 'Styling Station 2', status: 'waiting', joinedTime: '10:40 AM', waitTimeMin: 20 }
    ],
    hourlyWaitData: [
      { time: '10 AM', waitMin: 15, crowd: 'low' },
      { time: '12 PM', waitMin: 25, crowd: 'moderate' },
      { time: '2 PM', waitMin: 10, crowd: 'low', isBest: true },
      { time: '4 PM', waitMin: 20, crowd: 'moderate' },
      { time: '6 PM', waitMin: 45, crowd: 'high', isPeak: true },
      { time: '8 PM', waitMin: 30, crowd: 'moderate' }
    ],
    bestTimeText: '1:00 PM – 3:00 PM',
    bestTimeExpectedWait: '10–15 minutes',
    bestTimeNote: 'Ideal slot with minimal queue between lunch hours.',
    stats: { todayVisitors: 45, completedToday: 38, avgWaitToday: '18 min', peakHour: '6:00 PM – 8:00 PM' }
  },
  {
    id: 'apex-bank',
    name: 'Metro Apex Bank (Central Branch)',
    tagline: 'Retail Banking, Loans, Forex & Corporate Counters',
    category: 'bank',
    categoryName: 'Bank',
    categoryIcon: '🏦',
    rating: 4.3,
    reviewCount: 189,
    distanceKm: 0.9,
    address: '50 Wall Street Avenue, Financial District',
    phone: '+1 (555) 991-0022',
    email: 'support@apexbank.com',
    openHours: '09:30 AM – 04:30 PM',
    isOpen: true,
    coverImage: 'https://images.unsplash.com/photo-1541354329998-f4d9a9f9297f?auto=format&fit=crop&w=1200&q=80',
    logo: '🏦',
    verified: true,
    status: 'active',
    avgServiceTimeMinutes: 4,
    maxCapacity: 30,
    currentOccupancy: 28,
    activeCounters: 3,
    activeServingToken: 71,
    services: [
      { id: 'cash-teller', name: 'Cash Deposit & Withdrawal', avgTime: 3, active: true },
      { id: 'accounts', name: 'New Accounts & KYC', avgTime: 8, active: true },
      { id: 'loans', name: 'Retail Loans & Forex', avgTime: 12, active: true }
    ],
    counters: [
      { id: 'bc1', name: 'Counter 1 (Cash)', staff: 'Teller Jason', serviceId: 'cash-teller', serviceName: 'Cash Teller', status: 'active', servingToken: 71 },
      { id: 'bc2', name: 'Counter 2 (Accounts)', staff: 'Officer Kelly', serviceId: 'accounts', serviceName: 'New Accounts', status: 'active', servingToken: 33 },
      { id: 'bc3', name: 'Counter 3 (Loans)', staff: 'Mgr. Vance', serviceId: 'loans', serviceName: 'Retail Loans', status: 'active', servingToken: 15 }
    ],
    queue: [
      { token: 71, customerName: 'Rachel Green', service: 'Cash Deposit', counter: 'Counter 1', status: 'serving', joinedTime: '10:45 AM', waitTimeMin: 0 },
      { token: 72, customerName: 'Ross Geller', service: 'Cash Deposit', counter: 'Counter 1', status: 'waiting', joinedTime: '10:48 AM', waitTimeMin: 3 },
      { token: 73, customerName: 'Monica Geller', service: 'Cash Deposit', counter: 'Counter 1', status: 'waiting', joinedTime: '10:50 AM', waitTimeMin: 7 }
    ],
    hourlyWaitData: [
      { time: '9:30 AM', waitMin: 12, crowd: 'low', isBest: true },
      { time: '11:00 AM', waitMin: 35, crowd: 'high' },
      { time: '1:00 PM', waitMin: 42, crowd: 'high', isPeak: true },
      { time: '2:30 PM', waitMin: 30, crowd: 'moderate' },
      { time: '4:00 PM', waitMin: 20, crowd: 'moderate' }
    ],
    bestTimeText: '9:30 AM – 10:30 AM',
    bestTimeExpectedWait: '10–12 minutes',
    bestTimeNote: 'Visit right upon opening to bypass midday rush.',
    stats: { todayVisitors: 165, completedToday: 137, avgWaitToday: '37 min', peakHour: '12:30 PM – 2:00 PM' }
  },
  {
    id: 'bella-italia',
    name: 'Bella Italia Trattoria & Pizzeria',
    tagline: 'Authentic Woodfired Pizza & Artisan Italian Dining',
    category: 'restaurant',
    categoryName: 'Restaurant',
    categoryIcon: '🍽',
    rating: 4.9,
    reviewCount: 730,
    distanceKm: 2.4,
    address: '74 Little Italy Lane, Waterfront Harbor',
    phone: '+1 (555) 332-9988',
    email: 'reservations@bellaitaliadining.com',
    openHours: '12:00 PM – 11:00 PM',
    isOpen: true,
    coverImage: 'https://images.unsplash.com/photo-1555396273-367ea4eb4db5?auto=format&fit=crop&w=1200&q=80',
    logo: '🍽',
    verified: true,
    status: 'active',
    avgServiceTimeMinutes: 20,
    maxCapacity: 25,
    currentOccupancy: 14,
    activeCounters: 2,
    activeServingToken: 12,
    services: [
      { id: 'table-2', name: 'Table for 2 (Indoor)', avgTime: 20, active: true },
      { id: 'table-4', name: 'Table for 4+ (Terrace)', avgTime: 30, active: true }
    ],
    counters: [
      { id: 'tc1', name: 'Host Desk 1', staff: 'Host Marco', serviceId: 'table-2', serviceName: 'Indoor Dining', status: 'active', servingToken: 12 },
      { id: 'tc2', name: 'Host Desk 2', staff: 'Host Sofia', serviceId: 'table-4', serviceName: 'Terrace Dining', status: 'active', servingToken: 8 }
    ],
    queue: [
      { token: 12, customerName: 'Tony Stark', service: 'Table for 2', counter: 'Host Desk 1', status: 'serving', joinedTime: '12:30 PM', waitTimeMin: 0 },
      { token: 13, customerName: 'Bruce Banner', service: 'Table for 2', counter: 'Host Desk 1', status: 'waiting', joinedTime: '12:40 PM', waitTimeMin: 15 }
    ],
    hourlyWaitData: [
      { time: '12 PM', waitMin: 15, crowd: 'low' },
      { time: '1 PM', waitMin: 35, crowd: 'moderate' },
      { time: '3 PM', waitMin: 10, crowd: 'low', isBest: true },
      { time: '7 PM', waitMin: 55, crowd: 'high', isPeak: true },
      { time: '9 PM', waitMin: 40, crowd: 'moderate' }
    ],
    bestTimeText: '3:00 PM – 5:30 PM',
    bestTimeExpectedWait: '10 minutes',
    bestTimeNote: 'Great for late lunch without table wait time.',
    stats: { todayVisitors: 112, completedToday: 98, avgWaitToday: '25 min', peakHour: '7:30 PM – 9:30 PM' }
  },
  {
    id: 'rto-central',
    name: 'Regional Transport Office (RTO Central)',
    tagline: 'Driving License, Vehicle Registration & Fitness Certificates',
    category: 'government',
    categoryName: 'Government Office',
    categoryIcon: '🏛',
    rating: 3.8,
    reviewCount: 940,
    distanceKm: 3.5,
    address: '100 Government Administrative Complex, Civic Center',
    phone: '+1 (555) 600-1122',
    email: 'rto.inquiries@state.gov',
    openHours: '09:00 AM – 05:00 PM',
    isOpen: true,
    coverImage: 'https://images.unsplash.com/photo-1526778548025-fa2f459cd5c1?auto=format&fit=crop&w=1200&q=80',
    logo: '🏛',
    verified: true,
    status: 'active',
    avgServiceTimeMinutes: 8,
    maxCapacity: 60,
    currentOccupancy: 42,
    activeCounters: 5,
    activeServingToken: 115,
    services: [
      { id: 'license', name: 'Learner & Permanent License', avgTime: 8, active: true },
      { id: 'vehicle-reg', name: 'RC Transfer & New Registration', avgTime: 10, active: true },
      { id: 'commercial', name: 'Commercial Fitness & Permits', avgTime: 12, active: true }
    ],
    counters: [
      { id: 'rc1', name: 'Window 1', staff: 'Officer Kumar', serviceId: 'license', serviceName: 'License Issue', status: 'active', servingToken: 115 },
      { id: 'rc2', name: 'Window 2', staff: 'Officer Ananya', serviceId: 'license', serviceName: 'License Issue', status: 'active', servingToken: 116 },
      { id: 'rc3', name: 'Window 3', staff: 'Officer George', serviceId: 'vehicle-reg', serviceName: 'Vehicle Registration', status: 'active', servingToken: 54 },
      { id: 'rc4', name: 'Window 4', staff: 'Officer Deepa', serviceId: 'vehicle-reg', serviceName: 'Vehicle Registration', status: 'active', servingToken: 55 },
      { id: 'rc5', name: 'Window 5', staff: 'Officer Tenzin', serviceId: 'commercial', serviceName: 'Commercial Permits', status: 'active', servingToken: 21 }
    ],
    queue: [
      { token: 115, customerName: 'Victor Stone', service: 'License Issue', counter: 'Window 1', status: 'serving', joinedTime: '09:40 AM', waitTimeMin: 0 },
      { token: 116, customerName: 'Wanda Maximoff', service: 'License Issue', counter: 'Window 2', status: 'serving', joinedTime: '09:42 AM', waitTimeMin: 0 },
      { token: 117, customerName: 'Xavier Charles', service: 'License Issue', counter: 'Window 1', status: 'waiting', joinedTime: '09:48 AM', waitTimeMin: 8 }
    ],
    hourlyWaitData: [
      { time: '9 AM', waitMin: 20, crowd: 'moderate' },
      { time: '11 AM', waitMin: 55, crowd: 'high', isPeak: true },
      { time: '1 PM', waitMin: 50, crowd: 'high' },
      { time: '2:30 PM', waitMin: 25, crowd: 'low', isBest: true },
      { time: '4 PM', waitMin: 45, crowd: 'high' }
    ],
    bestTimeText: '2:30 PM – 3:30 PM',
    bestTimeExpectedWait: '20–25 minutes',
    bestTimeNote: 'Post-lunch counter rotation reduces average queue congestion.',
    stats: { todayVisitors: 320, completedToday: 278, avgWaitToday: '55 min', peakHour: '10:30 AM – 1:00 PM' }
  },
  {
    id: 'precision-labs',
    name: 'Precision Diagnostics & Pathology Center',
    tagline: 'High Precision Blood Work, MRI, CT Scan & Ultrasound',
    category: 'diagnostics',
    categoryName: 'Diagnostic Center',
    categoryIcon: '🧪',
    rating: 4.7,
    reviewCount: 340,
    distanceKm: 1.8,
    address: '22 Science Park Highway, Tech Hub',
    phone: '+1 (555) 432-8877',
    email: 'reports@precisionpath.com',
    openHours: '06:30 AM – 08:00 PM',
    isOpen: true,
    coverImage: 'https://images.unsplash.com/photo-1579684385127-1ef15d508118?auto=format&fit=crop&w=1200&q=80',
    logo: '🧪',
    verified: true,
    status: 'active',
    avgServiceTimeMinutes: 5,
    maxCapacity: 20,
    currentOccupancy: 4,
    activeCounters: 2,
    activeServingToken: 31,
    services: [
      { id: 'blood', name: 'Fasting Blood & Urine Samples', avgTime: 5, active: true },
      { id: 'radiology', name: 'X-Ray & Ultrasound', avgTime: 15, active: true }
    ],
    counters: [
      { id: 'pc1', name: 'Phlebotomy Room 1', staff: 'Lab Tech Sam', serviceId: 'blood', serviceName: 'Blood Collection', status: 'active', servingToken: 31 },
      { id: 'pc2', name: 'Phlebotomy Room 2', staff: 'Lab Tech Nora', serviceId: 'blood', serviceName: 'Blood Collection', status: 'active', servingToken: 32 }
    ],
    queue: [
      { token: 31, customerName: 'Yusuf Islam', service: 'Blood Collection', counter: 'Room 1', status: 'serving', joinedTime: '10:45 AM', waitTimeMin: 0 },
      { token: 32, customerName: 'Zoe Saldana', service: 'Blood Collection', counter: 'Room 2', status: 'serving', joinedTime: '10:47 AM', waitTimeMin: 0 },
      { token: 33, customerName: 'Adam Sandler', service: 'Blood Collection', counter: 'Room 1', status: 'waiting', joinedTime: '10:52 AM', waitTimeMin: 5 }
    ],
    hourlyWaitData: [
      { time: '7 AM', waitMin: 35, crowd: 'high', isPeak: true },
      { time: '9 AM', waitMin: 25, crowd: 'moderate' },
      { time: '11 AM', waitMin: 10, crowd: 'low', isBest: true },
      { time: '2 PM', waitMin: 8, crowd: 'low', isBest: true },
      { time: '5 PM', waitMin: 15, crowd: 'low' }
    ],
    bestTimeText: '11:00 AM – 2:00 PM',
    bestTimeExpectedWait: '8–10 minutes',
    bestTimeNote: 'Morning fasting rush clears after 10:30 AM.',
    stats: { todayVisitors: 95, completedToday: 91, avgWaitToday: '10 min', peakHour: '7:00 AM – 9:00 AM' }
  }
];

const INITIAL_REVIEWS = [
  {
    id: 'rev-1',
    businessId: 'city-care-hospital',
    userName: 'Elena Rostova',
    userAvatar: 'https://images.unsplash.com/photo-1494790108377-be9c29b29330?auto=format&fit=crop&w=120&q=80',
    rating: 5,
    date: 'Yesterday',
    service: 'General Consultation',
    comment: 'Saved me more than 45 minutes! I checked QueueSense before leaving my house, saw the moderate crowd at 2 PM, and was called to Counter 1 almost immediately upon arrival.',
    reply: {
      from: 'City Care Hospital Management',
      date: '1 day ago',
      text: 'Thank you Elena! We are pleased that our live queue integration helped make your medical visit seamless.'
    }
  },
  {
    id: 'rev-2',
    businessId: 'city-care-hospital',
    userName: 'Karan Mehra',
    userAvatar: 'https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?auto=format&fit=crop&w=120&q=80',
    rating: 4,
    date: '3 days ago',
    service: 'Specialist Consultation',
    comment: 'Estimated wait time was accurate within 2 minutes. The live step tracker made waiting relaxed instead of anxious.',
    reply: null
  },
  {
    id: 'rev-3',
    businessId: 'city-care-hospital',
    userName: 'Sophia Martinez',
    userAvatar: 'https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&w=120&q=80',
    rating: 5,
    date: '1 week ago',
    service: 'Billing & Insurance',
    comment: 'The digital token pass with live position countdown is brilliant. Every hospital in the city needs this.',
    reply: null
  }
];

const INITIAL_USER = {
  id: 'usr-jenil',
  name: 'Jenil Patel',
  email: 'jenil@example.com',
  phone: '+1 (555) 782-9011',
  role: 'user',
  avatar: 'https://images.unsplash.com/photo-1535713875002-d1d0cf377fde?auto=format&fit=crop&w=150&q=80',
  activeToken: {
    tokenNumber: 48,
    businessId: 'city-care-hospital',
    businessName: 'City Care Hospital',
    serviceName: 'General Consultation',
    counterAssigned: 'Counter 1 (Dr. Patel)',
    joinedAt: '10:30 AM',
    initialAhead: 5,
    currentAhead: 5,
    servingToken: 43,
    estimatedWaitMinutes: 25,
    status: 'waiting', // waiting, serving, completed, cancelled
    qrCode: 'QS-TKN-48-CCH-2026'
  },
  favorites: ['city-care-hospital', 'looks-salon', 'apex-bank', 'precision-labs'],
  history: [
    { id: 'h1', businessId: 'city-care-hospital', businessName: 'City Care Hospital', service: 'General Consultation', token: 32, date: 'Aug 28, 2026', waitTime: '18 min', status: 'Completed', rated: 5 },
    { id: 'h2', businessId: 'looks-salon', businessName: 'Looks Luxury Salon', service: 'Master Haircut', token: 14, date: 'Aug 20, 2026', waitTime: '12 min', status: 'Completed', rated: 5 },
    { id: 'h3', businessId: 'apex-bank', businessName: 'Metro Apex Bank', service: 'Cash Deposit', token: 65, date: 'Aug 14, 2026', waitTime: '22 min', status: 'Completed', rated: 4 },
    { id: 'h4', businessId: 'precision-labs', businessName: 'Precision Diagnostics', service: 'Blood Collection', token: 28, date: 'Aug 02, 2026', waitTime: '8 min', status: 'Completed', rated: 5 }
  ],
  notifications: [
    { id: 'n1', title: 'Token Joined', message: 'You have joined the queue for General Consultation at City Care Hospital (#48).', time: '10:30 AM', read: false, type: 'info' },
    { id: 'n2', title: 'Queue Moving Fast', message: 'Counter 1 is serving patients quickly. Estimated wait is 25 minutes.', time: '10:32 AM', read: false, type: 'success' },
    { id: 'n3', title: 'Past Visit Feedback', message: 'How was your recent visit to Looks Luxury Salon? Tap to leave a rating.', time: 'Aug 21, 2026', read: true, type: 'neutral' }
  ]
};

const INITIAL_ADMIN_STATS = {
  totalUsers: 2450,
  totalBusinesses: 186,
  activeQueues: 72,
  todayVisitors: 1280,
  pendingApprovals: 8,
  resolvedComplaints: 94.2
};
