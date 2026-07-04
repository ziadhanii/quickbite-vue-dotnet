import api from '@/services/api.js'

export default {
  async getMenuItems() {
    try {
      const response = await api.get('/menuItem')
      return response.data
    } catch (error) {
      console.error('Error fetching menu items:', error)
      throw error
    }
  },
}
