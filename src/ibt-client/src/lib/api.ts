import axios from 'axios'

// Development: .env.development sets VITE_API_URL=http://localhost:5001/api (API on its own port).
// Production: the API serves this app from the same domain, so a relative /api URL is used.
const baseURL = import.meta.env.VITE_API_URL ?? '/api'
const ACCESS = 'accessToken'
const REFRESH = 'refreshToken'

export interface Tokens { accessToken: string; refreshToken: string }
export interface Result<T> { success: boolean; data: T | null; message: string | null }
export interface Paginated<T> { items: T[]; pageNumber: number; totalPages: number; totalCount: number }

export const isLoggedIn = () => localStorage.getItem(ACCESS) !== null

export function saveTokens(tokens: Tokens) {
  localStorage.setItem(ACCESS, tokens.accessToken)
  localStorage.setItem(REFRESH, tokens.refreshToken)
}

export function clearTokens() {
  localStorage.removeItem(ACCESS)
  localStorage.removeItem(REFRESH)
}

export const api = axios.create({ baseURL })

api.interceptors.request.use((config) => {
  const token = localStorage.getItem(ACCESS)
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

// Access tokens last 15 minutes. On a 401, get a new one once and repeat the request.
let refreshing: Promise<void> | null = null

async function refresh() {
  const { data } = await axios.post<Result<Tokens>>(`${baseURL}/auth/refresh`, {
    refreshToken: localStorage.getItem(REFRESH),
  })
  if (!data.success || !data.data) throw new Error('Session expired')
  saveTokens(data.data)
}

api.interceptors.response.use(undefined, async (error) => {
  const request = error.config
  if (error.response?.status !== 401 || request._retried || !localStorage.getItem(REFRESH)) throw error
  request._retried = true
  try {
    refreshing ??= refresh().finally(() => { refreshing = null })
    await refreshing
  } catch {
    clearTokens()
    window.location.href = '/login'
    throw error
  }
  return api(request)
})
