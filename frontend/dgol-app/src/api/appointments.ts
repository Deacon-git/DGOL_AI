import client from './client'
import type { Appointment, CreateAppointmentRequest, PagedResult } from '../types/appointment'

export const appointmentsApi = {
  getAll: (page = 1, pageSize = 20, status?: string) =>
    client.get<PagedResult<Appointment>>('/appointments', { params: { page, pageSize, status } }).then((r) => r.data),

  getByDate: (date: string) =>
    client.get<Appointment[]>('/appointments/by-date', { params: { date } }).then((r) => r.data),

  create: (data: CreateAppointmentRequest) =>
    client.post<Appointment>('/appointments', data).then((r) => r.data),

  updateStatus: (id: number, status: string) =>
    client.patch<Appointment>(`/appointments/${id}/status`, { status }).then((r) => r.data),

  delete: (id: number) =>
    client.delete(`/appointments/${id}`),
}
