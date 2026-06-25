import axiosClient from './axiosClient';
import type { LoginRequest, LoginResponse } from '../types';

const authApi = {
  staffLogin: (data: LoginRequest) =>
    axiosClient.post<LoginResponse>('/Auth/staff/login', data),

  customerLogin: (data: LoginRequest) =>
    axiosClient.post<LoginResponse>('/Auth/customer/login', data),

  register: (data: { fullName: string; phone: string; email: string; password: string }) =>
    axiosClient.post('/Auth/register', data),
};

export default authApi;
