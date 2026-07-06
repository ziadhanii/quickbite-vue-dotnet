import Swal from 'sweetalert2'

const toastOptions = {
  toast: true,
  position: 'top-end',
  showConfirmButton: false,
  timer: 1500,
  timerProgressBar: true,
}

export function useSweetAlert() {
  const fire = (options) => Swal.fire(options)

  const showSuccess = (message, options = {}) => {
    return fire({
      ...toastOptions,
      icon: 'success',
      title: message,
      ...options,
    })
  }

  const showError = (message, options = {}) => {
    return fire({
      ...toastOptions,
      icon: 'error',
      title: message,
      ...options,
    })
  }

  const showWarning = (message, options = {}) => {
    return fire({
      ...toastOptions,
      icon: 'warning',
      title: message,
      ...options,
    })
  }

  const showInfo = (message, options = {}) => {
    return fire({
      ...toastOptions,
      icon: 'info',
      title: message,
      ...options,
    })
  }

  const showConfirm = (
    message,
    {
      title = 'Are you sure?',
      confirmButtonText = 'Yes',
      cancelButtonText = 'Cancel',
      confirmButtonColor = '#198754',
      cancelButtonColor = '#dc3545',
      ...options
    } = {},
  ) => {
    return fire({
      title,
      text: message,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText,
      cancelButtonText,
      confirmButtonColor,
      cancelButtonColor,
      ...options,
    })
  }

  const showLoading = (title = 'Loading...') => {
    return fire({
      title,
      allowOutsideClick: false,
      allowEscapeKey: false,
      didOpen: () => {
        Swal.showLoading()
      },
    })
  }

  const close = () => Swal.close()

  return {
    fire,
    showSuccess,
    showError,
    showWarning,
    showInfo,
    showConfirm,
    showLoading,
    close,
  }
}
