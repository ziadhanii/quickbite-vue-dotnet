<script>
export default {
  name: 'NotFound',
}
</script>

<template>
  <div class="container p-4 d-flex justify-content-center align-items-center">
    <div class="card border-0 shadow-lg text-center p-5" style="max-width: 600px">
      <div class="mb-4">
        <i class="bi bi-exclamation-circle-fill text-warning display-1"></i>
      </div>

      <h1 class="display-4 fw-bold text-dark">404</h1>

      <h3 class="mb-3">Page Not Found</h3>

      <p class="text-secondary mb-4">
        The page you are looking for doesn't exist, may have been moved, or the URL is incorrect.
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
