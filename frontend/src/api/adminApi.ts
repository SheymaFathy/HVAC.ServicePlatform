import { axiosInstance } from './axiosInstance';
import { AdminRequestResponse } from '../types';

export const adminApi = {
  getRequests: async (): Promise<AdminRequestResponse[]> => {
    const response = await axiosInstance.get<AdminRequestResponse[]>('/api/admin/requests');
    return response.data;
  },
  assignEngineer: async (requestId: number, engineerId: number): Promise<void> => {
    await axiosInstance.post(`/api/admin/requests/${requestId}/assign?engineerId=${engineerId}`);
  },
};
