import api from './api';

export const budgetService = {
  // Get current budget status (defaults to current month)
  getStatus: async (month = null, year = null) => {
    const params = {};
    if (month) params.month = month;
    if (year) params.year = year;
    
    const response = await api.get('/budget/status', { params });
    return response.data;
  },

  // Get budget history for multiple months
  getHistory: async (months = 12) => {
    const response = await api.get('/budget/history', { 
      params: { months } 
    });
    return response.data;
  },

  // Request budget increase (Manager only)
  requestIncrease: async (requestedAmount, reason) => {
    const response = await api.post('/budget/request', {
      requestedAmount,
      reason
    });
    return response.data;
  },

  // Get all budget requests (Finance only)
  getRequests: async (status = null) => {
    const params = status ? { status } : {};
    const response = await api.get('/budget/requests', { params });
    return response.data;
  },

  // Approve budget request (Finance only)
  approveRequest: async (requestId, notes = null) => {
    const response = await api.put(`/budget/requests/${requestId}/approve`, {
      notes
    });
    return response.data;
  },

  // Reject budget request (Finance only)
  rejectRequest: async (requestId, notes = null) => {
    const response = await api.put(`/budget/requests/${requestId}/reject`, {
      notes
    });
    return response.data;
  },

  // Get manager's budget status (Finance only)
  getManagerStatus: async (managerId, month = null, year = null) => {
    const params = {};
    if (month) params.month = month;
    if (year) params.year = year;
    
    const response = await api.get(`/budget/manager-status/${managerId}`, { params });
    return response.data;
  }
};
