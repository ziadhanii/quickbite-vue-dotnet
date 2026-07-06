<template>
  <div class="container px-3">
    <div v-if="loading" class="d-flex justify-content-center align-items-center min-vh-100">
      <div class="spinner-grow text-success" role="status">
        <span class="visually-hidden">Loading...</span>
      </div>
    </div>

    <div v-else>
      <div
        class="card-header d-flex flex-column flex-md-row justify-content-between align-items-md-center p-3"
      >
        <div>
          <h2 class="h5 text-success">Menu Items</h2>
          <p class="mb-0 text-muted small">Manage your restaurant's offerings</p>
        </div>

        <button
          class="btn btn-success btn-sm rounded-1 px-4 py-2"
          @click="router.push({ name: APP_ROUTE_NAMES.CREATE_MENU_ITEM })"
        >
          <i class="bi bi-plus-square me-2"></i>
          Add Item
        </button>
      </div>

      <div class="card-body p-3">
        <div v-if="!menuItems.length" class="text-center py-5 text-muted">No menu items found.</div>

        <div v-else class="table-responsive">
          <table class="table table-hover align-middle mb-0">
            <thead>
              <tr>
                <th>Item</th>
                <th>Category</th>
                <th>Price</th>
                <th>Tag</th>
                <th class="text-end">Actions</th>
              </tr>
            </thead>

            <tbody>
              <tr v-for="menuItem in menuItems" :key="menuItem.id">
                <td>
                  <div class="d-flex align-items-center">
                    <img
                      :src="CONFIG_IMAGE_URL + menuItem.image"
                      :alt="menuItem.name"
                      class="rounded object-fit-cover me-2"
                      style="width: 50px; height: 50px"
                    />

                    <span class="fw-semibold">{{ menuItem.name }}</span>
                  </div>
                </td>

                <td>
                  <span class="badge bg-success-subtle text-success">
                    {{ menuItem.category }}
                  </span>
                </td>

                <td>${{ Number(menuItem.price).toFixed(2) }}</td>

                <td>
                  <span v-if="menuItem.specialTag" class="badge bg-info-subtle text-info">
                    {{ menuItem.specialTag }}
                  </span>

                  <span v-else class="text-muted">-</span>
                </td>

                <td class="text-end">
                  <div class="d-flex justify-content-end gap-2">
                    <button
                      class="btn btn-sm btn-outline-success"
                      @click="editMenuItem(menuItem.id)"
                    >
                      <i class="bi bi-pencil-square"></i>
                    </button>

                    <button
                      class="btn btn-sm btn-outline-danger"
                      :disabled="deletingId === menuItem.id"
                      @click="removeMenuItem(menuItem.id)"
                    >
                      <span
                        v-if="deletingId === menuItem.id"
                        class="spinner-border spinner-border-sm"
                      ></span>

                      <i v-else class="bi bi-trash3-fill"></i>
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'

import { CONFIG_IMAGE_URL } from '@/constants/config'
import { APP_ROUTE_NAMES } from '@/constants/routeNames'

import menuItemService from '@/services/menu-item.service'
import { useSweetAlert } from '@/composables/swal.js'

const router = useRouter()

const { showConfirm, showSuccess, showError } = useSweetAlert()

const loading = ref(true)

const deletingId = ref(null)

const menuItems = ref([])

const fetchMenuItems = async () => {
  try {
    menuItems.value = await menuItemService.getMenuItems()
  } catch (error) {
    console.error(error)
    await showError('Failed to load menu items.')
  } finally {
    loading.value = false
  }
}

const editMenuItem = (id) => {
  router.push({
    name: APP_ROUTE_NAMES.EDIT_MENU_ITEM,
    params: { id },
  })
}

const removeMenuItem = async (id) => {
  const result = await showConfirm('This action cannot be undone.')

  if (!result.isConfirmed) return

  deletingId.value = id

  try {
    await menuItemService.deleteMenuItem(id)

    menuItems.value = menuItems.value.filter((item) => item.id !== id)

    await showSuccess('Menu item deleted successfully.')
  } catch (error) {
    console.error(error)
    await showError('Failed to delete menu item.')
  } finally {
    deletingId.value = null
  }
}

onMounted(fetchMenuItems)
</script>
