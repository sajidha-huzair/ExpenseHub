import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { expenseService, categoryService } from '../services/api';
import budgetRequestService from '../services/budgetRequestService';
import { useAuth } from '../context/AuthContext';
import Layout from '../components/Layout';
import AddExpenseModal from '../components/AddExpenseModal';
import ReceiptModal from '../components/ReceiptModal';

const ExpenseHistory = () => {
  const navigate = useNavigate();
  const { isManager, isFinance } = useAuth();
  const [expenses, setExpenses] = useState([]);
  const [categories, setCategories] = useState([]);
  const [loading, setLoading] = useState(true);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [filters, setFilters] = useState({
    startDate: '',
    endDate: '',
    categoryId: ''
  });
  const [showBudgetRequestModal, setShowBudgetRequestModal] = useState(false);
  const [budgetRequestData, setBudgetRequestData] = useState({
    amount: '',
    reason: ''
  });
  const [showReceiptModal, setShowReceiptModal] = useState(false);
  const [selectedReceipt, setSelectedReceipt] = useState(null);

  useEffect(() => {
    fetchData();
  }, []);

  const fetchData = async () => {
    try {
      const [expensesRes, categoriesRes] = await Promise.all([
        expenseService.getAll(),
        categoryService.getAll()
      ]);
      setExpenses(expensesRes.data);
      setCategories(categoriesRes.data);
    } catch (error) {
      console.error('Error fetching data:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleFilterChange = (e) => {
    const { name, value } = e.target;
    setFilters(prev => ({ ...prev, [name]: value }));
  };

  const handleDelete = async (id) => {
    if (window.confirm('Are you sure you want to delete this expense?')) {
      try {
        await expenseService.delete(id);
        setExpenses(expenses.filter(exp => exp.expenseId !== id));
      } catch (error) {
        alert('Failed to delete expense');
      }
    }
  };

  const handleApprove = async (id) => {
    try {
      const response = await expenseService.approve(id, '');
      
      // Check if budget request is needed
      if (response.data.needsBudgetRequest) {
        const budgetInfo = response.data.budgetInfo;
        
        // Auto-fill the budget request form
        setBudgetRequestData({
          amount: budgetInfo.shortfallAmount.toFixed(2),
          reason: `Budget increase needed to approve expense: ${budgetInfo.categoryName} - ${budgetInfo.expenseDescription} ($${budgetInfo.expenseAmount.toFixed(2)}). Current budget: $${budgetInfo.currentBudget.toFixed(2)}, Current used: $${budgetInfo.currentUsed.toFixed(2)}, Shortfall: $${budgetInfo.shortfallAmount.toFixed(2)}`
        });
        
        // Show budget request modal
        setShowBudgetRequestModal(true);
        
        // Show notification
        alert(`Expense approved but exceeds budget. Budget increase request form opened. Please submit the request to Finance for approval.`);
      }
      
      fetchData(); // Refresh the list
    } catch (error) {
      alert(error.response?.data?.message || 'Failed to approve expense');
    }
  };

  const handleReject = async (id) => {
    const notes = prompt('Enter rejection reason (optional):');
    if (notes !== null) {
      try {
        await expenseService.reject(id, notes);
        fetchData(); // Refresh the list
      } catch (error) {
        alert('Failed to reject expense');
      }
    }
  };

  const handleFinalizeApproval = async (id) => {
    if (window.confirm('Allocate budget and finalize approval for this expense?')) {
      try {
        await expenseService.finalizeApproval(id);
        fetchData(); // Refresh the list
        alert('Expense approved and budget allocated successfully!');
      } catch (error) {
        alert(error.response?.data?.message || 'Failed to finalize approval');
      }
    }
  };

  const handleSubmitBudgetRequest = async (e) => {
    e.preventDefault();
    try {
      const amount = parseFloat(budgetRequestData.amount);
      if (isNaN(amount) || amount <= 0) {
        alert('Please enter a valid amount');
        return;
      }
      
      if (!budgetRequestData.reason.trim()) {
        alert('Please provide a reason for the budget increase');
        return;
      }
      
      await budgetRequestService.requestBudgetIncrease(amount, budgetRequestData.reason);
      setShowBudgetRequestModal(false);
      setBudgetRequestData({ amount: '', reason: '' });
      alert('Budget increase request submitted successfully! Finance will review your request.');
    } catch (error) {
      console.error('Failed to request budget increase:', error);
      alert(error.response?.data?.message || 'Failed to submit budget request');
    }
  };

  const handleViewReceipt = (receiptUrl) => {
    setSelectedReceipt(receiptUrl);
    setShowReceiptModal(true);
  };

  const filteredExpenses = expenses.filter(expense => {
    if (filters.categoryId && expense.categoryId !== parseInt(filters.categoryId)) {
      return false;
    }
    if (filters.startDate && new Date(expense.date) < new Date(filters.startDate)) {
      return false;
    }
    if (filters.endDate && new Date(expense.date) > new Date(filters.endDate)) {
      return false;
    }
    return true;
  });

  const formatCurrency = (amount) => {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD'
    }).format(amount);
  };

  const formatDate = (dateString) => {
    return new Date(dateString).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric'
    });
  };

  if (loading) {
    return (
      <Layout>
        <div className="flex items-center justify-center h-64">
          <div className="relative">
            <div className="animate-spin rounded-full h-16 w-16 border-4 border-primary-200"></div>
            <div className="animate-spin rounded-full h-16 w-16 border-4 border-t-primary-600 absolute top-0 left-0"></div>
          </div>
        </div>
      </Layout>
    );
  }

  return (
    <Layout>
      <AddExpenseModal 
        isOpen={isModalOpen} 
        onClose={() => setIsModalOpen(false)} 
        onSuccess={fetchData}
      />

      <ReceiptModal
        isOpen={showReceiptModal}
        onClose={() => {
          setShowReceiptModal(false);
          setSelectedReceipt(null);
        }}
        receiptUrl={selectedReceipt}
      />

      {/* Budget Request Modal */}
      {showBudgetRequestModal && (
        <div className="fixed inset-0 bg-black/60 backdrop-blur-sm flex items-center justify-center z-50 p-4">
          <div className="bg-white rounded-2xl shadow-2xl p-8 max-w-md w-full mx-4 transform transition-all">
            <div className="flex items-center gap-3 mb-4">
              <div className="p-3 bg-gradient-to-br from-primary-500 to-primary-600 rounded-xl">
                <svg className="w-6 h-6 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 8c-1.657 0-3 .895-3 2s1.343 2 3 2 3 .895 3 2-1.343 2-3 2m0-8c1.11 0 2.08.402 2.599 1M12 8V7m0 1v8m0 0v1m0-1c-1.11 0-2.08-.402-2.599-1M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
              </div>
              <h2 className="text-2xl font-bold text-primary-700">Request Budget Increase</h2>
            </div>
            <p className="text-sm text-gray-600 mb-6 bg-primary-50 p-3 rounded-lg border border-primary-200">
              💡 The expense you approved exceeds your current budget. Submit a request to Finance for budget allocation.
            </p>
            <form onSubmit={handleSubmitBudgetRequest}>
              <div className="mb-4">
                <label htmlFor="amount" className="block text-sm font-semibold text-gray-700 mb-2">
                  Additional Budget Required
                </label>
                <div className="relative">
                  <span className="absolute left-4 top-1/2 transform -translate-y-1/2 text-gray-500 font-medium">$</span>
                  <input
                    type="number"
                    id="amount"
                    value={budgetRequestData.amount}
                    onChange={(e) => setBudgetRequestData({ ...budgetRequestData, amount: e.target.value })}
                    className="w-full pl-10 pr-4 py-3 border-2 border-gray-200 rounded-xl focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-primary-500 transition duration-200"
                    step="0.01"
                    min="0"
                    required
                    placeholder="0.00"
                  />
                </div>
              </div>
              <div className="mb-6">
                <label htmlFor="reason" className="block text-sm font-semibold text-gray-700 mb-2">
                  Reason for Request
                </label>
                <textarea
                  id="reason"
                  value={budgetRequestData.reason}
                  onChange={(e) => setBudgetRequestData({ ...budgetRequestData, reason: e.target.value })}
                  className="w-full px-4 py-3 border-2 border-gray-200 rounded-xl focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-primary-500 transition duration-200"
                  rows="4"
                  required
                  placeholder="Explain why this budget increase is needed..."
                />
              </div>
              <div className="flex justify-end gap-3">
                <button
                  type="button"
                  onClick={() => {
                    setShowBudgetRequestModal(false);
                    setBudgetRequestData({ amount: '', reason: '' });
                  }}
                  className="px-6 py-3 text-gray-700 bg-gray-100 rounded-xl hover:bg-gray-200 focus:outline-none focus:ring-2 focus:ring-gray-400 transition duration-200 font-medium"
                >
                  Cancel
                </button>
                <button
                  type="submit"
                  className="px-6 py-3 bg-gradient-to-r from-primary-600 to-primary-700 text-white rounded-xl hover:from-primary-700 hover:to-primary-800 focus:outline-none focus:ring-2 focus:ring-primary-500 focus:ring-offset-2 shadow-lg hover:shadow-xl transition duration-200 font-semibold"
                >
                  Submit Request
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
      
      <div className="space-y-6">
        <div className="flex justify-between items-center bg-gradient-to-r from-primary-500/10 via-accent-500/10 to-primary-500/10 rounded-2xl p-4 border border-primary-200/50">
          <div>
            <h1 className="text-2xl font-bold text-primary-700">Expense History 📊</h1>
            <p className="text-gray-600 mt-1 text-sm">View and manage your expenses</p>
          </div>
          <button
            onClick={() => setIsModalOpen(true)}
            className="px-5 py-2.5 bg-gradient-to-r from-primary-600 to-primary-700 text-white rounded-xl hover:from-primary-700 hover:to-primary-800 focus:outline-none focus:ring-2 focus:ring-primary-500 focus:ring-offset-2 flex items-center gap-2 shadow-lg hover:shadow-xl transform hover:scale-105 transition duration-300 font-semibold text-sm"
          >
            <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" />
            </svg>
            Add Expense
          </button>
        </div>

        {/* Filters */}
        <div className="bg-white/80 backdrop-blur-sm rounded-2xl shadow-xl p-6 border border-gray-100">
          <div className="flex items-center gap-3 mb-6">
            <div className="p-2 bg-gradient-to-br from-accent-500 to-accent-600 rounded-lg">
              <svg className="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M3 4a1 1 0 011-1h16a1 1 0 011 1v2.586a1 1 0 01-.293.707l-6.414 6.414a1 1 0 00-.293.707V17l-4 4v-6.586a1 1 0 00-.293-.707L3.293 7.293A1 1 0 013 6.586V4z" />
              </svg>
            </div>
            <h3 className="text-xl font-bold text-primary-700">Filters</h3>
          </div>
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div>
              <label htmlFor="startDate" className="block text-sm font-semibold text-gray-700 mb-2">
                From Date
              </label>
              <input
                type="date"
                id="startDate"
                name="startDate"
                value={filters.startDate}
                onChange={handleFilterChange}
                className="w-full px-4 py-3 border-2 border-gray-200 rounded-xl focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-primary-500 transition duration-200"
              />
            </div>
            <div>
              <label htmlFor="endDate" className="block text-sm font-semibold text-gray-700 mb-2">
                To Date
              </label>
              <input
                type="date"
                id="endDate"
                name="endDate"
                value={filters.endDate}
                onChange={handleFilterChange}
                className="w-full px-4 py-3 border-2 border-gray-200 rounded-xl focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-primary-500 transition duration-200"
              />
            </div>
            <div>
              <label htmlFor="categoryId" className="block text-sm font-semibold text-gray-700 mb-2">
                Category
              </label>
              <select
                id="categoryId"
                name="categoryId"
                value={filters.categoryId}
                onChange={handleFilterChange}
                className="w-full px-4 py-3 border-2 border-gray-200 rounded-xl focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-primary-500 transition duration-200 bg-white"
              >
                <option value="">All Categories</option>
                {categories.map(category => (
                  <option key={category.categoryId} value={category.categoryId}>
                    {category.name}
                  </option>
                ))}
              </select>
            </div>
          </div>
        </div>

        {/* Expenses Table */}
        <div className="bg-white/80 backdrop-blur-sm rounded-2xl shadow-xl overflow-hidden border border-gray-100">
          <div className="overflow-x-auto">
            <table className="min-w-full divide-y divide-gray-200">
              <thead className="bg-gradient-to-r from-gray-50 to-gray-100">
                <tr>
                  <th className="px-6 py-4 text-left text-xs font-bold text-gray-700 uppercase tracking-wider">
                    Date
                  </th>
                  {(isManager || isFinance) && (
                    <th className="px-6 py-4 text-left text-xs font-bold text-gray-700 uppercase tracking-wider">
                      Employee
                    </th>
                  )}
                  <th className="px-6 py-4 text-left text-xs font-bold text-gray-700 uppercase tracking-wider">
                    Category
                  </th>
                  <th className="px-6 py-4 text-left text-xs font-bold text-gray-700 uppercase tracking-wider">
                    Description
                  </th>
                  <th className="px-6 py-4 text-left text-xs font-bold text-gray-700 uppercase tracking-wider">
                    Receipt
                  </th>
                  <th className="px-6 py-4 text-left text-xs font-bold text-gray-700 uppercase tracking-wider">
                    Amount
                  </th>
                  <th className="px-6 py-4 text-left text-xs font-bold text-gray-700 uppercase tracking-wider">
                    Status
                  </th>
                  <th className="px-6 py-4 text-left text-xs font-bold text-gray-700 uppercase tracking-wider">
                    Actions
                  </th>
                </tr>
              </thead>
              <tbody className="bg-white divide-y divide-gray-100">
                {filteredExpenses.length > 0 ? (
                  filteredExpenses.map((expense) => (
                    <tr key={expense.expenseId} className="hover:bg-gradient-to-r hover:from-primary-50/50 hover:to-accent-50/50 transition duration-200">
                      <td className="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900">
                        {formatDate(expense.expenseDate)}
                      </td>
                      {(isManager || isFinance) && (
                        <td className="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900">
                          {expense.userName}
                        </td>
                      )}
                      <td className="px-6 py-4 whitespace-nowrap text-sm">
                        <span className="px-3 py-1.5 text-xs font-semibold rounded-full bg-gradient-to-r from-primary-100 to-primary-200 text-primary-800 border border-primary-300">
                          {expense.categoryName || 'Uncategorized'}
                        </span>
                      </td>
                      <td className="px-6 py-4 text-sm text-gray-700 max-w-xs truncate">
                        {expense.description || 'No description'}
                      </td>
                      <td className="px-6 py-4 whitespace-nowrap text-sm">
                        {expense.receiptUrl ? (
                          <button
                            onClick={() => handleViewReceipt(expense.receiptUrl)}
                            className="inline-flex items-center gap-2 px-3 py-1.5 bg-gradient-to-r from-primary-500 to-primary-600 text-white rounded-lg hover:from-primary-600 hover:to-primary-700 transition duration-200 shadow-sm hover:shadow-md font-medium"
                          >
                            <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
                              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" />
                            </svg>
                            View
                          </button>
                        ) : (
                          <span className="text-gray-400 text-xs italic">No receipt</span>
                        )}
                      </td>
                      <td className="px-6 py-4 whitespace-nowrap text-sm font-bold text-gray-900">
                        {formatCurrency(expense.amount)}
                      </td>
                      <td className="px-6 py-4 whitespace-nowrap">
                        <span className={`px-3 py-1.5 text-xs font-bold rounded-full border ${
                          expense.status === 'Approved' ? 'bg-gradient-to-r from-green-100 to-green-200 text-green-800 border-green-300' :
                          expense.status === 'Approved-Pending-Budget' ? 'bg-gradient-to-r from-blue-100 to-blue-200 text-blue-800 border-blue-300' :
                          expense.status === 'Rejected' ? 'bg-gradient-to-r from-red-100 to-red-200 text-red-800 border-red-300' :
                          'bg-gradient-to-r from-yellow-100 to-yellow-200 text-yellow-800 border-yellow-300'
                        }`}>
                          {expense.status === 'Approved-Pending-Budget' ? 'Awaiting Budget' : expense.status}
                        </span>
                        {expense.approvalNotes && (
                          <p className="text-xs text-gray-500 mt-2 italic">{expense.approvalNotes}</p>
                        )}
                      </td>
                      <td className="px-6 py-4 whitespace-nowrap text-sm font-medium space-x-2">
                        {(isManager || isFinance) && expense.status === 'Pending' && (
                          <>
                            <button
                              onClick={() => handleApprove(expense.expenseId)}
                              className="inline-flex items-center px-3 py-1.5 bg-gradient-to-r from-green-500 to-green-600 text-white rounded-lg hover:from-green-600 hover:to-green-700 transition duration-200 shadow-sm hover:shadow-md font-medium"
                            >
                              ✓ Approve
                            </button>
                            <button
                              onClick={() => handleReject(expense.expenseId)}
                              className="inline-flex items-center px-3 py-1.5 bg-gradient-to-r from-red-500 to-red-600 text-white rounded-lg hover:from-red-600 hover:to-red-700 transition duration-200 shadow-sm hover:shadow-md font-medium"
                            >
                              ✕ Reject
                            </button>
                          </>
                        )}
                        {isFinance && expense.status === 'Approved-Pending-Budget' && (
                          <button
                            onClick={() => handleFinalizeApproval(expense.expenseId)}
                            className="inline-flex items-center px-3 py-1.5 bg-gradient-to-r from-blue-500 to-blue-600 text-white rounded-lg hover:from-blue-600 hover:to-blue-700 transition duration-200 shadow-sm hover:shadow-md font-medium"
                          >
                            💰 Allocate Budget
                          </button>
                        )}
                        <button
                          onClick={() => handleDelete(expense.expenseId)}
                          className="inline-flex items-center px-3 py-1.5 bg-gradient-to-r from-gray-500 to-gray-600 text-white rounded-lg hover:from-gray-600 hover:to-gray-700 transition duration-200 shadow-sm hover:shadow-md font-medium"
                        >
                          🗑️ Delete
                        </button>
                      </td>
                    </tr>
                  ))
                ) : (
                  <tr>
                    <td colSpan={isManager || isFinance ? "8" : "7"} className="px-6 py-12 text-center">
                      <div className="flex flex-col items-center gap-3">
                        <div className="p-4 bg-gray-100 rounded-full">
                          <svg className="w-12 h-12 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
                          </svg>
                        </div>
                        <p className="text-gray-500 font-medium">No expenses found</p>
                        <p className="text-gray-400 text-sm">Try adjusting your filters or add a new expense</p>
                      </div>
                    </td>
                  </tr>
                )}
              </tbody>
            </table>
          </div>
        </div>

        {/* Summary */}
        {filteredExpenses.length > 0 && (
          <div className="bg-gradient-to-br from-primary-500 to-primary-600 rounded-2xl shadow-xl p-6 text-white">
            <div className="flex justify-between items-center">
              <div className="flex items-center gap-3">
                <div className="p-3 bg-white/20 backdrop-blur-sm rounded-xl">
                  <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 7h6m0 10v-3m-3 3h.01M9 17h.01M9 14h.01M12 14h.01M15 11h.01M12 11h.01M9 11h.01M7 21h10a2 2 0 002-2V5a2 2 0 00-2-2H7a2 2 0 00-2 2v14a2 2 0 002 2z" />
                  </svg>
                </div>
                <span className="text-xl font-semibold">Total Amount:</span>
              </div>
              <span className="text-3xl font-bold">
                {formatCurrency(filteredExpenses.reduce((sum, exp) => sum + exp.amount, 0))}
              </span>
            </div>
          </div>
        )}
      </div>
    </Layout>
  );
};

export default ExpenseHistory;
