import axios from 'axios'
import router from '@/router/routes'
import { CONFIG_API_URL } from '@/constants/config'
import { APP_ROUTE_NAMES } from '@/constants/routeNames'

const api = axios.create({
  baseURL: CONFIG_API_URL,
  timeout: 10000,
  headers: {
    Accept: 'application/json',
    'Content-Type': 'application/json',
  },
})

api.interceptors.request.use(
  (config) => {
    const accessToken = localStorage.getItem('accessToken')

    if (accessToken) {
      config.headers.Authorization = `Bearer ${accessToken}`
    }

    return config
  },
  (error) => Promise.reject(error),
)

api.interceptors.response.use(
  (response) => {
    console.group(`✅ ${response.config.method?.toUpperCase()} ${response.config.url}`)
    console.log('Status:', response.status)
    console.log('Response:', response.data)
    console.groupEnd()

    return response
  },

  async (error) => {
    console.group(`❌ ${error.config?.method?.toUpperCase()} ${error.config?.url}`)

    console.log('Status:', error.response?.status)
    console.log('Response:', error.response?.data)
    console.log('Error:', error)

    console.groupEnd()

    const status = error.response?.status

    switch (status) {
      case 401:
        localStorage.removeItem('accessToken')

        if (router.currentRoute.value.path !== '/login') {
          await router.push(APP_ROUTE_NAMES.SIGN_IN)
        }
        break

      case 403:
        if (router.currentRoute.value.path !== '/no-access') {
          await router.push(APP_ROUTE_NAMES.ACCESS_DENIED)
        }
        break

      case 500:
        console.error('Internal Server Error')
        break
    }

    return Promise.reject(error)
  },
)

export default api
