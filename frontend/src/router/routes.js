import { createRouter, createWebHistory } from 'vue-router'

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
    { path: '/', name: 'Home', component: Home },
    { path: '/no-access', name: 'NoAccess', component: NoAccess },
    { path: '/login', name: 'SignIn', component: SignIn },
    { path: '/register', name: 'SignUp', component: SignUp },
    { path: '/cart', name: 'ShoppingCart', component: ShoppingCart },
    { path: '/menu', name: 'MenuItemList', component: MenuItemList },
    { path: '/menu/upsert/:id?', name: 'MenuItemUpsert', component: MenuItemUpsert },
    { path: '/order/confirmation', name: 'OrderConfirmation', component: OrderConfirmation },
    { path: '/orders', name: 'OrderHistoryList', component: OrderHistoryList },
    { path: '/admin/orders', name: 'OrderManagement', component: OrderManagement },
    { path: '/:pathMatch(.*)*', name: 'NotFound', component: NotFound },
  ],
})

export default routes
