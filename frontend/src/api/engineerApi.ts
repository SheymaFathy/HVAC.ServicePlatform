import { axiosInstance } from './axiosInstance';
import { EngineerRequest } from '../types';

export const engineerApi = {
  getAssignedRequests: async (): Promise<EngineerRequest[]> => {
    const response = await axiosInstance.get<EngineerRequest[]>('/api/engineer/requests');
    return response.data;
  },
  startRequest: async (id: number): Promise<void> => {
    await axiosInstance.put(`/api/engineer/requests/${id}/start`);
  },
  completeRequest: async (id: number): Promise<void> => {
    await axiosInstance.put(`/api/engineer/requests/${id}/complete`);
  },
};
