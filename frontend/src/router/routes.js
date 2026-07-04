import { createRouter, createWebHistory } from 'vue-router'
import { APP_ROUTE_NAMES } from '../constants/routeNames.js'

import Home from '../views/home/Home.vue'
import NoAccess from '../views/auth/NoAccess.vue'
import NotFound from '../views/auth/NotFound.vue'
import SignIn from '../views/auth/SignIn.vue'
import SignUp from '../views/auth/SignUp.vue'
import ShoppingCart from '../views/cart/ShoppingCart.vue'
import MenuItemList from '../views/menu-item/MenuItemList.vue'
import MenuItemUpsert from '../views/menu-item/MenuItemUpsert.vue'
import OrderConfirmation from '../views/order/OrderConfirmation.vue'
import OrderHistoryList from '../views/order/OrderHistoryList.vue'
import OrderManagement from '../views/order/OrderManagement.vue'

const routes = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', name: APP_ROUTE_NAMES.HOME, component: Home },
    { path: '/no-access', name: APP_ROUTE_NAMES.ACCESS_DENIED, component: NoAccess },
    { path: '/login', name: APP_ROUTE_NAMES.SIGN_IN, component: SignIn },
    { path: '/register', name: APP_ROUTE_NAMES.SIGN_UP, component: SignUp },
    { path: '/cart', name: APP_ROUTE_NAMES.CART, component: ShoppingCart },
    { path: '/menu', name: APP_ROUTE_NAMES.MENU_ITEM_LIST, component: MenuItemList },
    { path: '/menu/create', name: APP_ROUTE_NAMES.CREATE_MENU_ITEM, component: MenuItemUpsert },
    { path: '/menu/edit/:id', name: APP_ROUTE_NAMES.EDIT_MENU_ITEM, component: MenuItemUpsert },
    {
      path: '/order/confirmation',
      name: APP_ROUTE_NAMES.ORDER_CONFIRM,
      component: OrderConfirmation,
    },
    { path: '/orders', name: APP_ROUTE_NAMES.ORDER_LIST, component: OrderHistoryList },
    { path: '/admin/orders', name: APP_ROUTE_NAMES.MANAGE_ORDER_ADMIN, component: OrderManagement },
    { path: '/:pathMatch(.*)*', name: APP_ROUTE_NAMES.NOT_FOUND, component: NotFound },
  ],
})

export default routes
