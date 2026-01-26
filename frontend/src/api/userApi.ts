import { axiosInstance } from './axiosInstance';
import { ServiceRequest, CreateServiceRequest } from '../types';

export const userApi = {
  getMyRequests: async (): Promise<ServiceRequest[]> => {
    const response = await axiosInstance.get<ServiceRequest[]>('/api/ServiceRequests/MyRequests');
    return response.data;
  },
  createServiceRequest: async (request: CreateServiceRequest): Promise<ServiceRequest> => {
    const response = await axiosInstance.post<ServiceRequest>('/api/ServiceRequests', request);
    return response.data;
  },
};
