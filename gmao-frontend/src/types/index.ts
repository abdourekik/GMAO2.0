// ── Auth ──────────────────────────────────────────────────────────────────────
export type UserRole = 'Admin' | 'Manager' | 'Technician';

// Matches Identity.API AuthResponse (flat, no nested user object)
export interface AuthResponse {
  token: string;
  email: string;
  firstName: string;
  lastName: string;
  userId: string;
  tenantId: string;
  expiresAt: string;
  role: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  tenantId: string;
}

// Local user shape stored in Zustand
export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  role: UserRole | string;
  tenantId: string;
}

// ── Shared ────────────────────────────────────────────────────────────────────
export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

// ── Equipment ─────────────────────────────────────────────────────────────────
// Matches Equipment.Domain.Entities.Equipment returned by backend
// Fields: Name, Description, SerialNumber, Model, Manufacturer,
//         PurchaseDate, PurchasePrice, Status, Location, Category, Notes
// NO categoryId, locationId, or criticality — those don't exist in backend
export type EquipmentStatus = 'Active' | 'Inactive' | 'Maintenance' | 'Retired';

export interface Equipment {
  id: string;
  name: string;
  serialNumber?: string;
  model?: string;
  manufacturer?: string;
  description?: string;
  purchaseDate?: string;
  purchasePrice?: number;
  status: EquipmentStatus;
  location?: string;
  category?: string;
  notes?: string;
  tenantId: string;
  createdAt: string;
  createdBy?: string;
  updatedAt?: string;
  isDeleted?: boolean;
  // Extra fields from UpdateEquipmentRequest
  lastMaintenanceDate?: string;
  nextMaintenanceDate?: string;
}

export interface CreateEquipmentDto {
  name: string;
  description?: string;
  serialNumber?: string;
  model?: string;
  manufacturer?: string;
  purchaseDate?: string;
  purchasePrice?: number;
  status?: EquipmentStatus;
  location?: string;
  category?: string;
  notes?: string;
}

// ── Work Orders ───────────────────────────────────────────────────────────────
export type WorkOrderStatus = 'Pending' | 'InProgress' | 'Completed' | 'Cancelled' | 'OnHold';
export type WorkOrderPriority = 'Low' | 'Medium' | 'High' | 'Critical';
export type WorkOrderType = 'Preventive' | 'Corrective' | 'Predictive' | 'Emergency' | 'Inspection';

export interface WorkOrder {
  id: string;
  title: string;
  description?: string;
  status: WorkOrderStatus;
  priority: WorkOrderPriority;
  type: WorkOrderType;
  equipmentId?: string;
  equipmentName?: string;
  assignedToId?: string;
  assignedToName?: string;
  scheduledDate?: string;
  completedDate?: string;
  estimatedDuration?: number;
  actualDuration?: number;
  notes?: string;
  createdAt: string;
}

export interface CreateWorkOrderDto {
  title: string;
  description?: string;
  priority: WorkOrderPriority;
  type: WorkOrderType;
  equipmentId?: string;
  scheduledDate?: string;
  estimatedDuration?: number;
}

export interface CompleteWorkOrderDto {
  actualDuration?: number;
  notes?: string;
}

// ── Inventory ─────────────────────────────────────────────────────────────────
export interface SparePart {
  id: string;
  name: string;
  partNumber?: string;
  description?: string;
  quantity: number;
  minQuantity: number;
  unitPrice?: number;
  unit?: string;
  supplierId?: string;
  supplierName?: string;
  location?: string;
  createdAt: string;
}

export interface StockMovement {
  id: string;
  sparePartId: string;
  sparePartName?: string;
  type: 'In' | 'Out' | 'Adjustment';
  quantity: number;
  reason: string;
  createdAt: string;
}

export interface CreateSparePartDto {
  name: string;
  partNumber?: string;
  description?: string;
  quantity: number;
  minQuantity: number;
  unitPrice?: number;
  unit?: string;
  location?: string;
  supplierId?: string;
}

// ── Planning ──────────────────────────────────────────────────────────────────
export type FrequencyType = 'Daily' | 'Weekly' | 'Monthly' | 'Quarterly' | 'Yearly';
export type ScheduleStatus = 'Active' | 'Inactive' | 'Draft';

export interface MaintenancePlan {
  id: string;
  title: string;
  description?: string;
  equipmentId?: string;
  equipmentName?: string;
  frequency: FrequencyType;
  intervalDays?: number;
  nextExecutionDate?: string;
  lastExecutionDate?: string;
  status: ScheduleStatus;
  estimatedDuration?: number;
  assignedToId?: string;
  notes?: string;
  createdAt: string;
}

export interface CreateMaintenancePlanDto {
  title: string;
  description?: string;
  equipmentId?: string;
  frequency: FrequencyType;
  intervalDays?: number;
  nextExecutionDate?: string;
  estimatedDuration?: number;
  notes?: string;
}

// ── Analytics ─────────────────────────────────────────────────────────────────
export interface DashboardStats {
  totalEquipment?: number;
  activeEquipment?: number;
  underMaintenance?: number;
  openWorkOrders?: number;
  completedWorkOrders?: number;
  overdueWorkOrders?: number;
  pendingWorkOrders?: number;
  lowStockParts?: number;
  mtbf?: number;
  mttr?: number;
}

export interface WorkOrderTrend  { month: string; created: number; completed: number; }
export interface EquipmentByStatus { status: string; count: number; }

// ── Notifications ─────────────────────────────────────────────────────────────
export type NotificationType = 'Info' | 'Warning' | 'Error' | 'Success';

export interface Notification {
  id: string;
  title?: string;
  message?: string;
  content?: string;
  type: NotificationType | string;
  isRead: boolean;
  createdAt: string;
  relatedEntityId?: string;
  relatedEntityType?: string;
  tenantId?: string;
}
