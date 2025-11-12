import axios from 'axios';

const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5105/api';

const api = axios.create({
  baseURL: API_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Add token to requests
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

// Handle token expiration
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

export const authService = {
  login: (credentials) => api.post('/auth/login', credentials),
  register: (userData) => api.post('/auth/register', userData),
  logout: () => {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
  },
};

export const expenseService = {
  getAll: (params) => api.get('/expenses', { params }),
  getById: (id) => api.get(`/expenses/${id}`),
  create: (expense) => api.post('/expenses', expense),
  update: (id, expense) => api.put(`/expenses/${id}`, expense),
  delete: (id) => api.delete(`/expenses/${id}`),
  getByDateRange: (startDate, endDate) => 
    api.get('/expenses/range', { params: { startDate, endDate } }),
  getPending: () => api.get('/expenses/pending'),
  approve: (id, notes) => api.post(`/expenses/${id}/approve`, { notes }),
  reject: (id, notes) => api.post(`/expenses/${id}/reject`, { notes }),
  finalizeApproval: (id) => api.post(`/expenses/${id}/finalize-approval`),
  uploadReceipt: (formData) => api.post('/expenses/upload-receipt', formData, {
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  }),
};

export const categoryService = {
  getAll: () => api.get('/categories'),
  create: (category) => api.post('/categories', category),
  update: (id, category) => api.put(`/categories/${id}`, category),
  delete: (id) => api.delete(`/categories/${id}`),
};

export const userService = {
  getAllUsers: () => api.get('/users/all'),
  getById: (id) => api.get(`/users/${id}`),
  update: (id, user) => api.put(`/users/${id}`, user),
  delete: (id) => api.delete(`/users/${id}`),
  toggleUserStatus: (userId, isActive) => api.put(`/users/${userId}/status`, { isActive }),
  updateBudget: (userId, monthlyBudget) => api.put(`/users/${userId}/budget`, { monthlyBudget }),
  updateMyBudget: (monthlyBudget) => api.put('/users/budget', { monthlyBudget }),
  getEmployees: () => api.get('/users/employees'),
  getManagers: () => api.get('/users/managers'),
  assignManager: (userId, managerId) => api.put(`/users/${userId}/assign-manager`, { managerId }),
};

export const reportService = {
  getByCategory: (startDate, endDate, status) => 
    api.get('/reports/by-category', { params: { startDate, endDate, status } }),
  getMonthly: (year) => 
    api.get('/reports/monthly', { params: { year } }),
  getUserExpenses: (userId, startDate, endDate) => 
    api.get(`/reports/user/${userId}`, { params: { startDate, endDate } }),
};

export default api;
