import api from './api';

const budgetRequestService = {
  // Manager: Request budget increase
  requestBudgetIncrease: async (requestedAmount, reason) => {
    const response = await api.post('/budget/request', {
      requestedAmount,
      reason
    });
    return response.data;
  },

  // Finance: Get all budget requests (optionally filtered by status)
  getBudgetRequests: async (status = null) => {
    const params = status ? { status } : {};
    const response = await api.get('/budget/requests', { params });
    return response.data;
  },

  // Finance: Approve budget request
  approveBudgetRequest: async (requestId, notes = '') => {
    const response = await api.put(`/budget/requests/${requestId}/approve`, {
      notes
    });
    return response.data;
  },

  // Finance: Reject budget request
  rejectBudgetRequest: async (requestId, notes = '') => {
    const response = await api.put(`/budget/requests/${requestId}/reject`, {
      notes
    });
    return response.data;
  }
};

export default budgetRequestService;
