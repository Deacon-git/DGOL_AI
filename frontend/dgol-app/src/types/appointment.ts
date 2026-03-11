export interface Appointment {
  id: number
  customerName: string
  customerPhone: string
  licensePlate: string
  vehicleModel: string
  scheduledAt: string
  serviceType: 'CambioGomme' | 'Deposito' | 'Ritiro'
  status: 'Programmato' | 'Completato' | 'Annullato'
  notes?: string
}

export interface CreateAppointmentRequest {
  customerName: string
  customerPhone: string
  licensePlate: string
  vehicleModel: string
  scheduledAt: string
  serviceType: string
  notes?: string
}

export interface PagedResult<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
  hasNextPage: boolean
  hasPreviousPage: boolean
}
