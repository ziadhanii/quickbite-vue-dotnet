<template>
  <div v-if="loading" class="d-flex justify-content-center align-items-center min-vh-100">
    <div
      class="spinner-grow text-success"
      style="width: 2.5rem; height: 2.5rem"
      role="status"
      aria-hidden="true"
    >
      <span class="visually-hidden">Loading...</span>
    </div>
  </div>

  <div v-else class="container">
    <div class="mb-4 border-bottom d-flex justify-content-between align-items-center py-3">
      <h3 class="fw-semibold text-success">
        {{ pageTitle }}
      </h3>

      <div class="d-flex gap-3">
        <button
          type="submit"
          form="menuForm"
          class="btn btn-success btn-sm rounded-1 px-4 py-2"
          :disabled="isSubmitting"
        >
          <span v-if="isSubmitting" class="spinner-border spinner-border-sm me-2"></span>

          {{ submitButtonText }}
        </button>

        <button
          type="button"
          class="btn btn-outline-secondary btn-sm rounded-1 px-4 py-2"
          :disabled="isSubmitting"
          @click="goBack"
        >
          Cancel
        </button>
      </div>
    </div>

    <div v-if="errors.length" class="alert alert-danger">
      <strong>Please fix the following errors:</strong>

      <ul class="mb-0 mt-2">
        <li v-for="error in errors" :key="error">
          {{ error }}
        </li>
      </ul>
    </div>

    <form id="menuForm" enctype="multipart/form-data" @submit.prevent="submitForm">
      <div class="row g-4">
        <div class="col-lg-7">
          <div class="d-flex flex-column gap-3">
            <div>
              <label for="name" class="form-label"> Item Name </label>

              <input
                id="name"
                v-model="menuItem.name"
                type="text"
                class="form-control"
                placeholder="Enter item name"
                :disabled="isSubmitting"
              />
            </div>

            <div>
              <label for="description" class="form-label"> Description </label>

              <textarea
                id="description"
                v-model="menuItem.description"
                class="form-control"
                rows="3"
                placeholder="Describe the menu item..."
                :disabled="isSubmitting"
              ></textarea>
            </div>

            <div>
              <label for="specialTag" class="form-label"> Special Tag (Optional) </label>

              <input
                id="specialTag"
                v-model="menuItem.specialTag"
                type="text"
                class="form-control"
                placeholder="e.g. Chef's Special"
                :disabled="isSubmitting"
              />
            </div>

            <div>
              <label for="category" class="form-label"> Category </label>

              <select
                id="category"
                v-model="menuItem.category"
                class="form-select"
                :disabled="isSubmitting"
              >
                <option value="" disabled>-- Select a category --</option>

                <option v-for="category in CATEGORIES" :key="category" :value="category">
                  {{ category }}
                </option>
              </select>
            </div>

            <div>
              <label for="price" class="form-label"> Price </label>

              <input
                id="price"
                v-model.number="menuItem.price"
                type="number"
                min="0"
                step="0.01"
                class="form-control"
                placeholder="Enter price"
                :disabled="isSubmitting"
              />
            </div>
          </div>
        </div>

        <div class="col-lg-5">
          <img
            v-if="previewImage"
            :src="previewImage"
            alt="Menu item preview"
            class="img-fluid rounded mb-3 w-100"
            style="aspect-ratio: 1 / 1; object-fit: cover"
          />

          <div>
            <label for="image" class="form-label"> Item Image </label>

            <input
              id="image"
              type="file"
              class="form-control"
              accept="image/*"
              :disabled="isSubmitting"
              @change="handleFileChange"
            />

            <div class="form-text">Leave empty to keep the current image.</div>
          </div>
        </div>
      </div>
    </form>
  </div>
</template>
<script setup>
import { computed, onMounted, onUnmounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'

import { APP_ROUTE_NAMES } from '@/constants/routeNames'
import { CATEGORIES } from '@/constants/constants'
import { CONFIG_IMAGE_URL } from '@/constants/config'

import menuItemService from '@/services/menu-item.service'
import { useSweetAlert } from '@/composables/swal.js'

const router = useRouter()
const route = useRoute()

const { showSuccess, showError } = useSweetAlert()

const isEditMode = computed(() => Boolean(route.params.id))

const loading = ref(isEditMode.value)
const isSubmitting = ref(false)
const errors = ref([])

const selectedImage = ref(null)
const imagePreview = ref('')

const createEmptyMenuItem = () => ({
  name: '',
  description: '',
  specialTag: '',
  category: '',
  price: 0,
  image: '',
})

const menuItem = reactive(createEmptyMenuItem())

const pageTitle = computed(() => (isEditMode.value ? 'Edit Menu Item' : 'Add Menu Item'))

const submitButtonText = computed(() => (isEditMode.value ? 'Update Item' : 'Create Item'))

const previewImage = computed(() => imagePreview.value || menuItem.image)

const resetForm = () => {
  Object.assign(menuItem, createEmptyMenuItem())

  if (imagePreview.value) {
    URL.revokeObjectURL(imagePreview.value)
  }

  selectedImage.value = null
  imagePreview.value = ''
  errors.value = []
}

const fetchMenuItem = async () => {
  if (!isEditMode.value) {
    loading.value = false
    return
  }

  resetForm()

  try {
    const data = await menuItemService.getMenuItemById(route.params.id)

    Object.assign(menuItem, {
      name: data.name ?? '',
      description: data.description ?? '',
      specialTag: data.specialTag ?? '',
      category: data.category ?? '',
      price: data.price ?? 0,
      image: data.image ? `${CONFIG_IMAGE_URL}${data.image}` : '',
    })
  } catch (error) {
    console.error(error)

    errors.value = ['Failed to load menu item details.']

    await showError('Failed to load menu item.')
  } finally {
    loading.value = false
  }
}

const validateForm = () => {
  errors.value = []

  const trimmedName = (menuItem.name ?? '').trim()
  const trimmedCategory = (menuItem.category ?? '').trim()

  if (trimmedName.length < 3) {
    errors.value.push('Name must be at least 3 characters long.')
  }

  if (menuItem.price <= 0) {
    errors.value.push('Price must be greater than 0.')
  }

  if (!trimmedCategory) {
    errors.value.push('Please select a category.')
  }

  if (!isEditMode.value && !selectedImage.value) {
    errors.value.push('Please upload an image.')
  }

  return errors.value.length === 0
}

const buildFormData = () => {
  const formData = new FormData()

  const data = {
    name: (menuItem.name ?? '').trim(),
    description: (menuItem.description ?? '').trim(),
    specialTag: (menuItem.specialTag ?? '').trim(),
    category: (menuItem.category ?? '').trim(),
    price: menuItem.price,
  }

  Object.entries(data).forEach(([key, value]) => {
    formData.append(key, value)
  })

  if (selectedImage.value) {
    formData.append('Image', selectedImage.value)
  }

  return formData
}

const handleFileChange = (event) => {
  const file = event.target.files?.[0] ?? null

  if (imagePreview.value) {
    URL.revokeObjectURL(imagePreview.value)
  }

  selectedImage.value = file

  if (!file) {
    imagePreview.value = ''
    return
  }

  imagePreview.value = URL.createObjectURL(file)
}

const goBack = () => {
  router.push({
    name: APP_ROUTE_NAMES.MENU_ITEM_LIST,
  })
}

const submitForm = async () => {
  if (!validateForm()) {
    return
  }

  isSubmitting.value = true

  try {
    const formData = buildFormData()

    if (isEditMode.value) {
      await menuItemService.updateMenuItem(route.params.id, formData)

      await showSuccess('Menu item updated successfully.')
    } else {
      await menuItemService.createMenuItem(formData)

      await showSuccess('Menu item created successfully.')
    }

    goBack()
  } catch (error) {
    console.error(error)

    errors.value = ['An error occurred while saving the menu item.']

    await showError('Failed to save menu item.')
  } finally {
    isSubmitting.value = false
  }
}

onMounted(fetchMenuItem)

onUnmounted(() => {
  if (imagePreview.value) {
    URL.revokeObjectURL(imagePreview.value)
  }
})
</script>
