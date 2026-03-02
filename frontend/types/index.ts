// ─── Auth ────────────────────────────────────────────────────────────────────
export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  userId: string;
  email: string;
  role: UserRole;
  // optional extras not in base DTO
  fullName?: string;
  hospitalId?: string;
  hospitalName?: string;
  // convenience alias populated on login
  token?: string;
}

export type UserRole = "SuperAdmin" | "HospitalAdmin" | "Doctor" | "Donor";

// ─── Common ──────────────────────────────────────────────────────────────────
export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}

export type BloodType =
  | "APositive" | "ANegative"
  | "BPositive" | "BNegative"
  | "ABPositive" | "ABNegative"
  | "OPositive" | "ONegative";

export type PriorityLevel = "Routine" | "Urgent" | "Critical" | "Emergency";
export type RequestStatus = "Pending" | "Approved" | "Fulfilled" | "Rejected" | "Cancelled" | "Expired";
export type OfferStatus  = "Pending" | "Accepted" | "Rejected" | "Completed" | "Expired";
export type DonorBadge   = "NewDonor" | "Bronze" | "Silver" | "Gold" | "Platinum" | "Legend";

// ─── Hospitals ───────────────────────────────────────────────────────────────
export interface HospitalDto {
  id: string;
  name: string;
  address: string;
  city: string;
  regionId: string;
  regionName: string;
  contactEmail: string;
  contactPhone: string;
  latitude: number;
  longitude: number;
  isActive: boolean;
  // optional extras that may be present in extended responses
  createdAt?: string;
}

// ─── Inventory ───────────────────────────────────────────────────────────────
export type ComponentType = "WholeBlood" | "RedBloodCells" | "Plasma" | "Platelets" | "Cryoprecipitate";

export interface BloodInventoryDto {
  id: string;
  hospitalId: string;
  hospitalName: string;
  bloodType: BloodType;
  componentType: ComponentType;
  quantityUnits: number;
  minimumThreshold: number;
  isBelowThreshold: boolean;
  lastUpdated: string;
  // Legacy / alias fields used by older pages
  availableUnits?: number;
  reservedUnits?: number;
  criticalThreshold?: number;
  isCritical?: boolean;
}

// ─── Blood Requests ──────────────────────────────────────────────────────────
export type BloodRequestStatus = "Pending" | "PartiallyFulfilled" | "Fulfilled" | "Cancelled" | "Expired";

export interface BloodRequestDto {
  id: string;
  requestingHospitalId: string;
  hospitalName: string;
  bloodType: BloodType;
  componentType: ComponentType;
  unitsNeeded: number;
  unitsFulfilled: number;
  priorityLevel: PriorityLevel;
  status: BloodRequestStatus;
  createdAt: string;
  updatedAt?: string;
  // Legacy / extended fields
  requestingHospitalName?: string;
  patientName?: string;
  notes?: string;
  requiredBy?: string;
  fulfilledAt?: string;
}

// ─── Exchange Offers ─────────────────────────────────────────────────────────
export interface ExchangeOfferDto {
  id: string;
  offeringHospitalId: string;
  offeringHospitalName: string;
  requestId: string;
  bloodType: BloodType;
  componentType: string;
  unitsOffered: number;
  status: OfferStatus;
  notes?: string;
  createdAt: string;
  respondedAt?: string;
}

// ─── Donors ──────────────────────────────────────────────────────────────────
export type AvailabilityStatus = "Available" | "Unavailable" | "OnCooldown";
export type NotificationChannel = "Email" | "SMS" | "Push";

export interface DonorDto {
  id: string;
  fullName: string;
  bloodType: BloodType;
  age: number;
  availabilityStatus: AvailabilityStatus;
  totalDonations: number;
  donorPoints: number;
  badge: DonorBadge;
  nextEligibleDate?: string;
  isEligible: boolean;
  preferredNotificationChannel: NotificationChannel;
  optedOutOfAlerts: boolean;
  // Extended / legacy fields (may be present in some response contexts)
  email?: string;
  phone?: string;
  city?: string;
  isAvailable?: boolean;
  lastDonationDate?: string;
  medicalConditions?: string;
  latitude?: number;
  longitude?: number;
  createdAt?: string;
}

// ─── Dashboard Stats ─────────────────────────────────────────────────────────
export interface AdminDashboardStats {
  totalHospitals: number;
  activeHospitals: number;
  totalDonors: number;
  activeDonors: number;
  pendingRequests: number;
  criticalInventories: number;
  totalTransfersThisMonth: number;
  bloodAvailability: BloodAvailabilityItem[];
  requestTrend: TrendItem[];
  donorRegistrationTrend: TrendItem[];
}

export interface BloodAvailabilityItem {
  bloodType: string;
  availableUnits: number;
  criticalCount: number;
}

export interface TrendItem {
  date: string;
  count: number;
}

// Allow the backend field names (camelCase aliases)
export type AdminDashboardStatsRaw = AdminDashboardStats;

export interface HospitalDashboardStats {
  totalInventoryUnits: number;
  criticalBloodTypes: number;
  pendingRequests: number;
  activeOffers: number;
  transfersThisMonth: number;
  inventoryByBloodType: BloodAvailabilityItem[];
  requestTrend: TrendItem[];
}

// ─── Notifications ───────────────────────────────────────────────────────────
export interface NotificationDto {
  id: string;
  title: string;
  message: string;
  isRead: boolean;
  createdAt: string;
  type: string;
}

// ─── Blood Compatibility ─────────────────────────────────────────────────────
export interface PublicBloodAvailabilityDto {
  hospitalName: string;
  city: string;
  bloodType: string;
  availableUnits: number;
  lastUpdated: string;
}
