import axiosClient from './axiosClient';
import type { Product, CreateProductRequest, PaginatedResponse } from '../types';

const productApi = {
  getAll: (params?: { page?: number; pageSize?: number; categoryId?: number; search?: string }) =>
    axiosClient.get<PaginatedResponse<Product>>('/products', { params }),

  getById: (id: number) =>
    axiosClient.get<Product>(`/products/${id}`),

  create: (data: CreateProductRequest) =>
    axiosClient.post<Product>('/products', data),

  update: (id: number, data: Partial<CreateProductRequest>) =>
    axiosClient.put<Product>(`/products/${id}`, data),

  delete: (id: number) =>
    axiosClient.delete(`/products/${id}`),
};

export default productApi;
