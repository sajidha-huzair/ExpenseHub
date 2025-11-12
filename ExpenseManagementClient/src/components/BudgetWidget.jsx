import { useState, useEffect } from 'react';
import { budgetService } from '../services/budgetService';
import { userService } from '../services/api';
import budgetRequestService from '../services/budgetRequestService';
import { useAuth } from '../context/AuthContext';

const BudgetWidget = () => {
  const { user } = useAuth();
  const [budgetStatus, setBudgetStatus] = useState(null);
  const [selectedMonth, setSelectedMonth] = useState(new Date().getMonth() + 1);
  const [selectedYear, setSelectedYear] = useState(new Date().getFullYear());
  const [loading, setLoading] = useState(true);
  const [showBudgetModal, setShowBudgetModal] = useState(false);
  const [budgetAmount, setBudgetAmount] = useState('');
  const [saving, setSaving] = useState(false);
  const [showRequestModal, setShowRequestModal] = useState(false);
  const [requestAmount, setRequestAmount] = useState('');
  const [requestReason, setRequestReason] = useState('');
  
  const isEmployee = user?.role === 'Employee';
  const isManager = user?.role === 'Manager';

  useEffect(() => {
    fetchBudgetStatus();
  }, [selectedMonth, selectedYear]);

  const fetchBudgetStatus = async () => {
    try {
      setLoading(true);
      const data = await budgetService.getStatus(selectedMonth, selectedYear);
      setBudgetStatus(data);
    } catch (error) {
      console.error('Failed to fetch budget status:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleSetBudget = async (e) => {
    e.preventDefault();
    try {
      setSaving(true);
      const amount = parseFloat(budgetAmount);
      if (isNaN(amount) || amount < 0) {
        alert('Please enter a valid budget amount');
        return;
      }
      
      await userService.updateMyBudget(amount);
      setShowBudgetModal(false);
      setBudgetAmount('');
      await fetchBudgetStatus();
      alert('Budget updated successfully!');
    } catch (error) {
      console.error('Failed to update budget:', error);
      alert(error.response?.data?.message || 'Failed to update budget');
    } finally {
      setSaving(false);
    }
  };

  const handleRequestBudget = async (e) => {
    e.preventDefault();
    try {
      setSaving(true);
      const amount = parseFloat(requestAmount);
      if (isNaN(amount) || amount <= 0) {
        alert('Please enter a valid amount');
        return;
      }
      
      if (!requestReason.trim()) {
        alert('Please provide a reason for the budget increase');
        return;
      }
      
      await budgetRequestService.requestBudgetIncrease(amount, requestReason);
      setShowRequestModal(false);
      setRequestAmount('');
      setRequestReason('');
      alert('Budget increase request submitted successfully! Finance will review your request.');
    } catch (error) {
      console.error('Failed to request budget increase:', error);
      alert(error.response?.data?.message || 'Failed to submit budget request');
    } finally {
      setSaving(false);
    }
  };

  const getStatusColor = () => {
    if (!budgetStatus) return 'bg-gray-200';
    
    switch (budgetStatus.status) {
      case 'WithinBudget':
        return 'bg-green-500';
      case 'ApproachingLimit':
        return 'bg-yellow-400';
      case 'NearLimit':
        return 'bg-orange-500';
      case 'OverBudget':
        return 'bg-red-500';
      default:
        return 'bg-gray-200';
    }
  };

  const getStatusText = () => {
    if (!budgetStatus) return 'Unknown';
    
    switch (budgetStatus.status) {
      case 'WithinBudget':
        return 'Within Budget';
      case 'ApproachingLimit':
        return 'Approaching Limit';
      case 'NearLimit':
        return 'Near Limit';
      case 'OverBudget':
        return 'Over Budget';
      default:
        return 'Unknown';
    }
  };

  const months = [
    'January', 'February', 'March', 'April', 'May', 'June',
    'July', 'August', 'September', 'October', 'November', 'December'
  ];

  const generateYearOptions = () => {
    const currentYear = new Date().getFullYear();
    const years = [];
    for (let i = currentYear - 2; i <= currentYear + 1; i++) {
      years.push(i);
    }
    return years;
  };

  if (loading) {
    return (
      <div className="bg-white/80 backdrop-blur-sm rounded-2xl shadow-xl p-6 border border-gray-100">
        <h2 className="text-2xl font-bold text-primary-700 mb-4">Monthly Budget</h2>
        <div className="animate-pulse space-y-4">
          <div className="h-4 bg-gradient-to-r from-gray-200 to-gray-300 rounded-full w-3/4"></div>
          <div className="h-8 bg-gradient-to-r from-gray-200 to-gray-300 rounded-full"></div>
          <div className="h-4 bg-gradient-to-r from-gray-200 to-gray-300 rounded-full w-1/2"></div>
        </div>
      </div>
    );
  }

  return (
    <div className="bg-gradient-to-br from-white via-primary-50/30 to-accent-50/30 backdrop-blur-sm rounded-2xl shadow-xl p-6 border border-primary-200/50">
      <div className="flex justify-between items-center mb-6">
        <div className="flex items-center gap-3">
          <div className="p-2 bg-gradient-to-br from-accent-500 to-accent-600 rounded-lg">
            <svg className="w-6 h-6 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 7h6m0 10v-3m-3 3h.01M9 17h.01M9 14h.01M12 14h.01M15 11h.01M12 11h.01M9 11h.01M7 21h10a2 2 0 002-2V5a2 2 0 00-2-2H7a2 2 0 00-2 2v14a2 2 0 002 2z" />
            </svg>
          </div>
          <h2 className="text-2xl font-bold text-primary-700">
            {user?.role === 'Finance' ? 'System Budget Overview' : 
             user?.role === 'Manager' ? 'Team Budget' : 
             'Monthly Budget'}
          </h2>
        </div>
        <div className="flex gap-2">
          <select
            value={selectedMonth}
            onChange={(e) => setSelectedMonth(parseInt(e.target.value))}
            className="px-4 py-2 border-2 border-primary-200 rounded-xl text-sm font-medium bg-white hover:border-primary-300 focus:outline-none focus:ring-2 focus:ring-primary-500 transition duration-200"
          >
            {months.map((month, index) => (
              <option key={index} value={index + 1}>
                {month}
              </option>
            ))}
          </select>
          <select
            value={selectedYear}
            onChange={(e) => setSelectedYear(parseInt(e.target.value))}
            className="px-4 py-2 border-2 border-primary-200 rounded-xl text-sm font-medium bg-white hover:border-primary-300 focus:outline-none focus:ring-2 focus:ring-primary-500 transition duration-200"
          >
            {generateYearOptions().map((year) => (
              <option key={year} value={year}>
                {year}
              </option>
            ))}
          </select>
        </div>
      </div>

      {budgetStatus && (
        <>
          {budgetStatus.budget === 0 ? (
            <div className="text-center py-10 bg-white/50 rounded-xl">
              <div className="mb-4 flex justify-center">
                <div className="p-4 bg-gradient-to-br from-gray-100 to-gray-200 rounded-2xl">
                  <svg className="w-16 h-16 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 8c-1.657 0-3 .895-3 2s1.343 2 3 2 3 .895 3 2-1.343 2-3 2m0-8c1.11 0 2.08.402 2.599 1M12 8V7m0 1v8m0 0v1m0-1c-1.11 0-2.08-.402-2.599-1M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                  </svg>
                </div>
              </div>
              <h3 className="text-xl font-bold text-gray-900 mb-2">No Budget Set</h3>
              {user?.role === 'Finance' ? (
                <>
                  <p className="text-gray-600 mb-6 max-w-md mx-auto">Set your organizational budget in Profile. This represents the total budget for the entire organization.</p>
                </>
              ) : user?.role === 'Manager' ? (
                <p className="text-gray-600 mb-6 max-w-md mx-auto">Your budget is allocated by Finance. Please contact Finance to set your budget.</p>
              ) : (
                <>
                  <p className="text-gray-600 mb-6 max-w-md mx-auto">Set your monthly budget to track your expenses effectively</p>
                  <button
                    onClick={() => setShowBudgetModal(true)}
                    className="px-6 py-3 bg-gradient-to-r from-primary-600 to-primary-700 text-white rounded-xl hover:from-primary-700 hover:to-primary-800 focus:outline-none focus:ring-2 focus:ring-primary-500 focus:ring-offset-2 shadow-lg hover:shadow-xl transform hover:scale-105 transition duration-300 font-semibold"
                  >
                    Set Budget
                  </button>
                </>
              )}
            </div>
          ) : (
            <>
              <div className="mb-6 bg-white/50 rounded-xl p-4">
                <div className="flex justify-between text-sm mb-3">
                  <span className="text-gray-700 font-medium">
                    ${budgetStatus.used.toFixed(2)} <span className="text-gray-500">of</span> ${budgetStatus.budget.toFixed(2)}
                  </span>
                  <span className={`font-bold text-lg ${
                    budgetStatus.status === 'WithinBudget' ? 'text-green-600' :
                    budgetStatus.status === 'ApproachingLimit' ? 'text-yellow-600' :
                    budgetStatus.status === 'NearLimit' ? 'text-yellow-700' :
                    'text-red-600'
                  }`}>
                    {budgetStatus.percentUsed.toFixed(1)}%
                  </span>
                </div>
                <div className="relative w-full bg-gray-200 rounded-full h-5 overflow-hidden shadow-inner">
                  <div
                    className={`h-5 rounded-full transition-all duration-500 ease-out ${
                      budgetStatus.status === 'WithinBudget' ? 'bg-gradient-to-r from-green-400 to-green-600' :
                      budgetStatus.status === 'ApproachingLimit' ? 'bg-gradient-to-r from-yellow-400 to-yellow-600' :
                      budgetStatus.status === 'NearLimit' ? 'bg-gradient-to-r from-yellow-500 to-yellow-700' :
                      'bg-gradient-to-r from-red-500 to-red-700'
                    }`}
                    style={{ width: `${Math.min(budgetStatus.percentUsed, 100)}%` }}
                  ></div>
                </div>
              </div>

              <div className="grid grid-cols-2 gap-4 mb-4">
                <div className="bg-white/60 rounded-xl p-4 border-2 border-gray-100">
                  <p className="text-gray-600 text-sm font-medium mb-1">Remaining</p>
                  <p className={`text-2xl font-bold ${
                    budgetStatus.remaining >= 0 ? 'text-green-600' : 'text-red-600'
                  }`}>
                    ${Math.abs(budgetStatus.remaining).toFixed(2)}
                    {budgetStatus.remaining < 0 && <span className="text-base ml-1">over</span>}
                  </p>
                </div>
                <div className="bg-white/60 rounded-xl p-4 border-2 border-gray-100">
                  <p className="text-gray-600 text-sm font-medium mb-1">Status</p>
                  <p className={`text-xl font-bold ${
                    budgetStatus.status === 'WithinBudget' ? 'text-green-600' :
                    budgetStatus.status === 'ApproachingLimit' ? 'text-yellow-600' :
                    budgetStatus.status === 'NearLimit' ? 'text-yellow-700' :
                    'text-red-600'
                  }`}>
                    {getStatusText()}
                  </p>
                </div>
              </div>

              {budgetStatus.status === 'OverBudget' && (
                <div className="mt-4 p-4 bg-gradient-to-r from-red-50 to-red-100 border-2 border-red-300 rounded-xl shadow-sm">
                  <div className="flex items-start gap-3">
                    <div className="p-2 bg-red-500 rounded-lg flex-shrink-0">
                      <svg className="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
                      </svg>
                    </div>
                    <div className="flex-1">
                      <p className="text-sm text-red-900 font-medium">
                        You have exceeded your monthly budget limit. Please review your expenses.
                      </p>
                      {isManager && (
                        <button
                          onClick={() => setShowRequestModal(true)}
                          className="mt-3 inline-flex items-center gap-2 text-sm text-blue-600 hover:text-blue-700 font-semibold"
                        >
                          <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" />
                          </svg>
                          Request Budget Increase from Finance
                        </button>
                      )}
                    </div>
                  </div>
                </div>
              )}

              {budgetStatus.status === 'NearLimit' && (
                <div className="mt-4 p-4 bg-gradient-to-r from-yellow-50 to-yellow-100 border-2 border-yellow-300 rounded-xl shadow-sm">
                  <div className="flex items-start gap-3">
                    <div className="p-2 bg-yellow-500 rounded-lg flex-shrink-0">
                      <svg className="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
                      </svg>
                    </div>
                    <div className="flex-1">
                      <p className="text-sm text-yellow-900 font-medium">
                        You are approaching your budget limit. Only ${budgetStatus.remaining.toFixed(2)} remaining.
                      </p>
                      {isManager && (
                        <button
                          onClick={() => setShowRequestModal(true)}
                          className="mt-3 inline-flex items-center gap-2 text-sm text-blue-600 hover:text-blue-700 font-semibold"
                        >
                          <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" />
                          </svg>
                          Request Budget Increase from Finance
                        </button>
                      )}
                    </div>
                  </div>
                </div>
              )}
              
              {isEmployee && (
                <div className="mt-4 text-center">
                  <button
                    onClick={() => {
                      setBudgetAmount(budgetStatus.budget.toString());
                      setShowBudgetModal(true);
                    }}
                    className="text-sm text-blue-600 hover:text-blue-700 font-medium"
                  >
                    Update Budget
                  </button>
                </div>
              )}
            </>
          )}
        </>
      )}

      {/* Budget Modal */}
      {showBudgetModal && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
          <div className="bg-white rounded-lg p-6 max-w-md w-full mx-4">
            <h3 className="text-xl font-semibold mb-4">Set Monthly Budget</h3>
            <form onSubmit={handleSetBudget}>
              <div className="mb-4">
                <label className="block text-sm font-medium text-gray-700 mb-2">
                  Budget Amount
                </label>
                <div className="relative">
                  <span className="absolute left-3 top-2 text-gray-500">$</span>
                  <input
                    type="number"
                    step="0.01"
                    min="0"
                    value={budgetAmount}
                    onChange={(e) => setBudgetAmount(e.target.value)}
                    className="w-full pl-8 pr-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                    placeholder="0.00"
                    required
                    autoFocus
                  />
                </div>
                <p className="mt-2 text-sm text-gray-500">
                  This budget will automatically reset at the start of each month.
                </p>
              </div>
              <div className="flex gap-3">
                <button
                  type="button"
                  onClick={() => {
                    setShowBudgetModal(false);
                    setBudgetAmount('');
                  }}
                  className="flex-1 px-4 py-2 border border-gray-300 text-gray-700 rounded-md hover:bg-gray-50"
                  disabled={saving}
                >
                  Cancel
                </button>
                <button
                  type="submit"
                  className="flex-1 px-4 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700 disabled:bg-blue-400"
                  disabled={saving}
                >
                  {saving ? 'Saving...' : 'Save Budget'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Budget Increase Request Modal (Manager) */}
      {showRequestModal && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
          <div className="bg-white rounded-lg p-6 max-w-md w-full mx-4">
            <h3 className="text-xl font-semibold mb-4">Request Budget Increase</h3>
            <form onSubmit={handleRequestBudget}>
              <div className="mb-4">
                <label className="block text-sm font-medium text-gray-700 mb-2">
                  Additional Budget Amount
                </label>
                <div className="relative">
                  <span className="absolute left-3 top-2 text-gray-500">$</span>
                  <input
                    type="number"
                    step="0.01"
                    min="0.01"
                    value={requestAmount}
                    onChange={(e) => setRequestAmount(e.target.value)}
                    className="w-full pl-8 pr-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                    placeholder="0.00"
                    required
                    autoFocus
                  />
                </div>
                <p className="mt-1 text-xs text-gray-500">
                  Current budget: ${budgetStatus?.budget.toFixed(2)}
                </p>
              </div>
              <div className="mb-4">
                <label className="block text-sm font-medium text-gray-700 mb-2">
                  Reason for Increase
                </label>
                <textarea
                  value={requestReason}
                  onChange={(e) => setRequestReason(e.target.value)}
                  className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                  rows="4"
                  placeholder="Explain why you need additional budget..."
                  required
                />
              </div>
              <div className="flex gap-3">
                <button
                  type="button"
                  onClick={() => {
                    setShowRequestModal(false);
                    setRequestAmount('');
                    setRequestReason('');
                  }}
                  className="flex-1 px-4 py-2 border border-gray-300 text-gray-700 rounded-md hover:bg-gray-50"
                  disabled={saving}
                >
                  Cancel
                </button>
                <button
                  type="submit"
                  className="flex-1 px-4 py-2 bg-blue-600 text-white rounded-md hover:bg-blue-700 disabled:bg-blue-400"
                  disabled={saving}
                >
                  {saving ? 'Submitting...' : 'Submit Request'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default BudgetWidget;
