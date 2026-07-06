<script>
export default {
  name: 'NoAccess',
}
</script>

<template>
  <div class="container min-vh-100 d-flex justify-content-center align-items-center">
    <div class="card border-0 shadow-lg text-center p-5" style="max-width: 550px">
      <div class="mb-4">
        <i class="bi bi-shield-lock-fill text-danger display-1"></i>
      </div>

      <h1 class="fw-bold mb-3">403 - Access Denied</h1>

      <p class="text-secondary mb-4">
        You do not have permission to access this page.
        Please contact your administrator if you believe this is an error.
      </p>

      <div class="d-flex justify-content-center gap-2">
        <RouterLink to="/" class="btn btn-primary">
          <i class="bi bi-house-door-fill me-2"></i>
          Home
        </RouterLink>

        <button class="btn btn-outline-secondary" @click="$router.back()">
          <i class="bi bi-arrow-left me-2"></i>
          Go Back
        </button>
      </div>
    </div>
  </div>
</template>

<style scoped>
.card {
  border-radius: 1rem;
}
</style>