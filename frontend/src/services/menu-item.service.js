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

  async getMenuItemById(id) {
    try {
      const response = await api.get(`/menuItem/${id}`)
      return response.data
    } catch (error) {
      console.error(`Error fetching menu item ${id}:`, error)
      throw error
    }
  },

  async createMenuItem(data) {
    try {
      const response = await api.post('/menuItem', data, {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      })
      return response.data
    } catch (error) {
      console.error('Error creating menu item:', error)
      throw error
    }
  },

  async updateMenuItem(id, data) {
    try {
      const response = await api.put(`/menuItem/${id}`, data, {
        headers: {
          'Content-Type': 'multipart/form-data',
        },
      })
      return response.data
    } catch (error) {
      console.error(`Error updating menu item ${id}:`, error)
      throw error
    }
  },

  async deleteMenuItem(id) {
    try {
      const response = await api.delete(`/menuItem/${id}`)
      return response.data
    } catch (error) {
      console.error(`Error deleting menu item ${id}:`, error)
      throw error
    }
  },
}
