import api from '@/services/api'

const ENDPOINT = '/menuItem'

const multipartConfig = {
  headers: {
    'Content-Type': 'multipart/form-data',
  },
}

export default {
  async getMenuItems() {
    const { data } = await api.get(ENDPOINT)
    return data
  },

  async getMenuItemById(id) {
    const { data } = await api.get(`${ENDPOINT}/${id}`)
    return data
  },

  async createMenuItem(formData) {
    const { data } = await api.post(ENDPOINT, formData, multipartConfig)
    return data
  },

  async updateMenuItem(id, formData) {
    const { data } = await api.put(`${ENDPOINT}/${id}`, formData, multipartConfig)
    return data
  },

  async deleteMenuItem(id) {
    const { data } = await api.delete(`${ENDPOINT}/${id}`)
    return data
  },
}
