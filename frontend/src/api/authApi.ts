import { axiosInstance } from './axiosInstance';
import { LoginRequest, LoginResponse } from '../types';

export const authApi = {
  login: async (credentials: LoginRequest): Promise<LoginResponse> => {
    const response = await axiosInstance.post<LoginResponse>('/api/Auth/login', credentials);
    return response.data;
  },
};
