export interface Tire {
  id: number
  brand: string
  model: string
  width: number
  aspectRatio: number
  rimDiameter: number
  season: 'Estate' | 'Inverno' | 'AllSeason'
  speedIndex: string
  loadIndex: string
  purchasePrice: number
  salePrice: number
  stockQuantity: number
  isActive: boolean
  size: string
}

export interface CreateTireRequest {
  brand: string
  model: string
  width: number
  aspectRatio: number
  rimDiameter: number
  season: string
  speedIndex: string
  loadIndex: string
  purchasePrice: number
  salePrice: number
  stockQuantity: number
}

export interface UpdateTireRequest {
  brand?: string
  model?: string
  purchasePrice?: number
  salePrice?: number
  stockQuantity?: number
  isActive?: boolean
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
