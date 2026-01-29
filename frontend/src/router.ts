import { createRouter, createWebHistory } from 'vue-router';
import { useAuthStore } from './stores/auth';

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/',
      redirect: '/notes'
    },
    {
      path: '/login',
      name: 'Login',
      component: () => import('./pages/LoginPage.vue'),
      meta: { requiresGuest: true }
    },
    {
      path: '/register',
      name: 'Register',
      component: () => import('./pages/RegisterPage.vue'),
      meta: { requiresGuest: true }
    },
    {
      path: '/notes',
      name: 'Notes',
      component: () => import('./pages/NotesPage.vue'),
      meta: { requiresAuth: true }
    },
    {
      path: '/notes/:id',
      name: 'NoteDetail',
      component: () => import('./pages/NoteDetailPage.vue'),
      meta: { requiresAuth: true }
    }
  ]
});

router.beforeEach(async (to, from, next) => {
  const authStore = useAuthStore();
  
  // Initialize auth
  if (!authStore.initialized) {
    await authStore.initialize();
  }
  
  // Redirect logic
  if (to.meta.requiresAuth && !authStore.isAuthenticated()) {
    next('/login');
  } else if (to.meta.requiresGuest && authStore.isAuthenticated()) {
    next('/notes');
  } else {
    next();
  }
});

export default router;