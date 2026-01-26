export enum RequestStatus {
  Pending = 0,
  Assigned = 1,
  InProgress = 2,
  Completed = 3,
  Cancelled = 4,
}

export enum Role {
  Admin = 'Admin',
  Engineer = 'Engineer',
  User = 'User',
}

export interface AdminRequestResponse {
  id: number;
  customerName: string;
  customerEmail: string;
  serviceName: string;
  acCount: number;
  estimatedPrice: number;
  status: string | RequestStatus; // Backend sends string from mapping
  engineerId: number | null;
  engineerName: string | null;
  createdAt: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
}

export interface User {
  id: number;
  name: string;
  email: string;
}

export interface Service {
  id: number;
  code: string;
  nameAr: string;
  nameEn: string;
  basePrice: number;
  isActive: boolean;
}

export interface ServiceRequest {
  id: number;
  serviceId: number;
  acCount: number;
  estimatedPrice: number;
  status: RequestStatus;
  createdAt: string;
}

export interface CreateServiceRequest {
  customerName: string;
  customerEmail: string;
  serviceId: number;
  acCount: number;
}

export interface EngineerRequest {
  id: number;
  serviceName: string;
  acCount: number;
  estimatedPrice: number;
  finalPrice: number | null;
  status: string; // Backend sends string
  preferredDateTime: string;
}

