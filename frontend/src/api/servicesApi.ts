import { axiosInstance } from './axiosInstance';
import { Service } from '../types';

export interface CreateServiceDto {
  code: string;
  nameAr: string;
  nameEn: string;
  descriptionAr: string;
  descriptionEn: string;
  basePrice: number;
}

export interface UpdateServiceDto {
  nameAr: string;
  nameEn: string;
  descriptionAr: string;
  descriptionEn: string;
  basePrice: number;
  isActive: boolean;
}

export const servicesApi = {
  getServices: async (): Promise<Service[]> => {
    const response = await axiosInstance.get<Service[]>('/api/Services');
    return response.data;
  },
  getService: async (id: number): Promise<Service> => {
    const response = await axiosInstance.get<Service>(`/api/Services/${id}`);
    return response.data;
  },
  createService: async (service: CreateServiceDto): Promise<Service> => {
    const response = await axiosInstance.post<Service>('/api/Services', service);
    return response.data;
  },
  updateService: async (id: number, service: UpdateServiceDto): Promise<Service> => {
    const response = await axiosInstance.put<Service>(`/api/Services/${id}`, service);
    return response.data;
  },
  deleteService: async (id: number): Promise<void> => {
    await axiosInstance.delete(`/api/Services/${id}`);
  },
};
