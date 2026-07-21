import { createRouter, createWebHistory } from 'vue-router';
import { useAuthStore } from '../stores/auth';
import LoginView from '../views/LoginView.vue';
import RegisterView from '../views/RegisterView.vue';

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      redirect: '/login'
    },
    {
      path: '/login',
      name: 'login',
      component: LoginView,
      meta: { requiresGuest: true }
    },
    {
      path: '/register',
      name: 'register',
      component: RegisterView,
      meta: { requiresGuest: true }
    },
    {
      path: '/marketplace',
      name: 'marketplace',
      component: () => import('../views/MarketplaceView.vue'),
      meta: { requiresAuth: true, role: 'Tenant' }
    },
    {
      path: '/owner-dashboard',
      name: 'owner-dashboard',
      component: () => import('../views/OwnerDashboardView.vue'),
      meta: { requiresAuth: true, role: 'Landlord' }
    },
    {
      path: '/contracts',
      name: 'contracts',
      component: () => import('../views/ContractsView.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/invoices',
      name: 'invoices',
      component: () => import('../views/MarketplaceView.vue'), // Placeholder route để không bị Warning Missing Path
      meta: { requiresAuth: true }
    },
    {
      path: '/iot',
      name: 'iot',
      component: () => import('../views/MarketplaceView.vue'), // Placeholder route
      meta: { requiresAuth: true }
    },
    {
      path: '/chat',
      name: 'chat',
      component: () => import('../views/ChatView.vue'),
      meta: { requiresAuth: true }
    }
  ]
});

// Navigation Guard chuẩn Vue Router 4 (Trả về value/undefined thay vì gọi next())
router.beforeEach((to) => {
  const authStore = useAuthStore();
  const isLoggedIn = !!authStore.token;
  const userRole = authStore.role;

  // 1. Nếu route yêu cầu Login nhưng chưa Đăng nhập -> Đá về Login
  if (to.meta.requiresAuth && !isLoggedIn) {
    return { name: 'login' };
  }

  // 2. Nếu đã Đăng nhập mà cố truy cập Login/Register -> Đá về Dashboard theo Role
  if (to.meta.requiresGuest && isLoggedIn) {
    if (userRole === 'Landlord') return { name: 'owner-dashboard' };
    if (userRole === 'Tenant') return { name: 'marketplace' };
    
    // Nếu token có nhưng role rác/không rõ -> Logout xả rác
    authStore.logout();
    return { name: 'login' };
  }

  // 3. Phân quyền Role (Chỉ chặn khi User vào sai trang quy định riêng của Role khác)
  if (to.meta.role && isLoggedIn && userRole !== to.meta.role) {
    // Xác định trang đích an toàn dựa theo Role của user
    const targetRoute = userRole === 'Landlord' ? 'owner-dashboard' : 'marketplace';

    // RẤT QUAN TRỌNG: Chỉ redirect nếu trang đích KHÁC với trang đang tới (Tránh Infinite Loop)
    if (to.name !== targetRoute) {
      return { name: targetRoute };
    }
  }

  // Mọi thứ hợp lệ -> Cho qua
  return true;
});

export default router;