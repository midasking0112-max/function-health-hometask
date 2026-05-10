import axios, { type AxiosInstance, type AxiosResponse } from 'axios'

const apiClient: AxiosInstance = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5000',
  headers: {
    'Content-Type': 'application/json',
    Accept: 'application/json'
  },
  timeout: 10_000
})

// ── Response interceptor ──────────────────────────────────────────────────────
apiClient.interceptors.response.use(
  (response: AxiosResponse) => response,
  (error) => {
    // Normalize error messages from the backend problem-detail format
    if (error.response?.data) {
      const { detail, title } = error.response.data
      error.message = detail ?? title ?? error.message
    }
    return Promise.reject(error)
  }
)

export default apiClient
