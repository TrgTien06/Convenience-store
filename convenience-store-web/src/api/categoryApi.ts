import axiosClient from './axiosClient';
import type { Category } from '../types';

const categoryApi = {
  getAll: () =>
    axiosClient.get<Category[]>('/categories'),

  getById: (id: number) =>
    axiosClient.get<Category>(`/categories/${id}`),

  create: (data: { name: string; parentId?: number; isPerishable: string; allowReturn: string }) =>
    axiosClient.post<Category>('/categories', data),
};

export default categoryApi;
