import client from './client'
import type { PagedResult, Tire, CreateTireRequest, UpdateTireRequest } from '../types/tire'

export const tiresApi = {
  getAll: (page = 1, pageSize = 20, season?: string, brand?: string) =>
    client.get<PagedResult<Tire>>('/tires', { params: { page, pageSize, season, brand } }).then((r) => r.data),

  getById: (id: number) =>
    client.get<Tire>(`/tires/${id}`).then((r) => r.data),

  search: (q: string) =>
    client.get<Tire[]>('/tires/search', { params: { q } }).then((r) => r.data),

  create: (data: CreateTireRequest) =>
    client.post<Tire>('/tires', data).then((r) => r.data),

  update: (id: number, data: UpdateTireRequest) =>
    client.put<Tire>(`/tires/${id}`, data).then((r) => r.data),

  delete: (id: number) =>
    client.delete(`/tires/${id}`),
}
