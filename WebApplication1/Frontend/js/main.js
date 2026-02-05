/**
 * Main JavaScript - Common Functions and Utilities
 */

// Utility Functions
const Utils = {
    /**
     * Show loading spinner
     */
    showLoader() {
        const loader = document.getElementById('pageLoader');
        if (loader) loader.style.display = 'flex';
    },

    /**
     * Hide loading spinner
     */
    hideLoader() {
        const loader = document.getElementById('pageLoader');
        if (loader) loader.style.display = 'none';
    },

    /**
     * Show toast notification
     */
    showToast(message, type = 'success') {
        // Create toast container if it doesn't exist
        let container = document.getElementById('toastContainer');
        if (!container) {
            container = document.createElement('div');
            container.id = 'toastContainer';
            container.className = 'position-fixed top-0 end-0 p-3';
            container.style.zIndex = '9999';
            document.body.appendChild(container);
        }

        const toastId = `toast-${Date.now()}`;
        const bgClass = type === 'success' ? 'bg-success' : 
                       type === 'error' ? 'bg-danger' : 
                       type === 'warning' ? 'bg-warning' : 'bg-info';

        const toastHtml = `
            <div id="${toastId}" class="toast ${bgClass} text-white" role="alert">
                <div class="toast-header ${bgClass} text-white">
                    <strong class="me-auto">
                        <i class="fas fa-${type === 'success' ? 'check-circle' : 
                                         type === 'error' ? 'exclamation-circle' : 
                                         type === 'warning' ? 'exclamation-triangle' : 'info-circle'} me-2"></i>
                        ${type.charAt(0).toUpperCase() + type.slice(1)}
                    </strong>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="toast"></button>
                </div>
                <div class="toast-body">
                    ${message}
                </div>
            </div>
        `;

        container.insertAdjacentHTML('beforeend', toastHtml);
        
        const toastElement = document.getElementById(toastId);
        const toast = new bootstrap.Toast(toastElement, { delay: 5000 });
        toast.show();

        // Remove toast element after it's hidden
        toastElement.addEventListener('hidden.bs.toast', () => {
            toastElement.remove();
        });
    },

    /**
     * Show alert
     */
    showAlert(message, type = 'danger', containerId = 'alertContainer') {
        const container = document.getElementById(containerId) || document.body;
        
        const alertHtml = `
            <div class="alert alert-${type} alert-dismissible fade show" role="alert">
                ${message}
                <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
            </div>
        `;

        // Clear previous alerts if container is specified
        if (containerId) {
            container.innerHTML = alertHtml;
        } else {
            container.insertAdjacentHTML('beforeend', alertHtml);
        }
    },

    /**
     * Format date
     */
    formatDate(dateString) {
        const date = new Date(dateString);
        return date.toLocaleDateString('en-US', {
            year: 'numeric',
            month: 'long',
            day: 'numeric',
            hour: '2-digit',
            minute: '2-digit'
        });
    },

    /**
     * Format relative time
     */
    formatRelativeTime(dateString) {
        const date = new Date(dateString);
        const now = new Date();
        const diffInSeconds = Math.floor((now - date) / 1000);

        if (diffInSeconds < 60) return 'Just now';
        if (diffInSeconds < 3600) return `${Math.floor(diffInSeconds / 60)} minutes ago`;
        if (diffInSeconds < 86400) return `${Math.floor(diffInSeconds / 3600)} hours ago`;
        if (diffInSeconds < 604800) return `${Math.floor(diffInSeconds / 86400)} days ago`;
        
        return this.formatDate(dateString);
    },

    /**
     * Get status badge HTML
     */
    getStatusBadge(status) {
        const statusClass = status.toLowerCase().replace(/[^a-z]/g, '');
        const statusLabels = {
            'pending': 'Pending',
            'inprogress': 'In Progress',
            'completed': 'Completed',
            'cancelled': 'Cancelled',
            'onhold': 'On Hold',
            'rejected': 'Rejected'
        };

        return `<span class="badge status-${statusClass}">${statusLabels[status] || status}</span>`;
    },

    /**
     * Get priority badge HTML
     */
    getPriorityBadge(priority) {
        const priorityClass = priority.toLowerCase();
        const priorityLabels = {
            'low': 'Low',
            'medium': 'Medium',
            'high': 'High',
            'critical': 'Critical'
        };

        const priorityColors = {
            'low': 'secondary',
            'medium': 'info',
            'high': 'warning',
            'critical': 'danger'
        };

        return `<span class="badge bg-${priorityColors[priority] || 'secondary'}">${priorityLabels[priority] || priority}</span>`;
    },

    /**
     * Validate email
     */
    isValidEmail(email) {
        const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        return re.test(email);
    },

    /**
     * Get URL parameter
     */
    getUrlParam(param) {
        const urlParams = new URLSearchParams(window.location.search);
        return urlParams.get(param);
    }
};

// Authentication Functions
const Auth = {
    /**
     * Check if user is logged in
     */
    isLoggedIn() {
        return api.auth.isLoggedIn();
    },

    /**
     * Get current user
     */
    getCurrentUser() {
        return api.auth.getUserData();
    },

    /**
     * Check if user is admin
     */
    isAdmin() {
        return api.auth.isAdmin();
    },

    /**
     * Login user
     */
    async login(email, password, rememberMe = false) {
        try {
            Utils.showLoader();
            const response = await api.auth.login({ email, password }, rememberMe);
            
            if (response.success) {
                Utils.showToast('Login successful!', 'success');
                this.updateNavUI();
                window.location.href = 'dashboard.html';
            } else {
                Utils.showToast(response.message || 'Login failed', 'error');
            }
        } catch (error) {
            console.error('Login error:', error);
            Utils.showToast(error.message || 'Login failed', 'error');
        } finally {
            Utils.hideLoader();
        }
    },

    /**
     * Register user
     */
    async register(userData) {
        try {
            Utils.showLoader();
            const response = await api.auth.register(userData);
            
            if (response.success) {
                Utils.showToast('Registration successful! Please login.', 'success');
                window.location.href = 'login.html';
            } else {
                Utils.showToast(response.message || 'Registration failed', 'error');
            }
        } catch (error) {
            console.error('Registration error:', error);
            Utils.showToast(error.message || 'Registration failed', 'error');
        } finally {
            Utils.hideLoader();
        }
    },

    /**
     * Logout user
     */
    async logout() {
        try {
            await api.auth.logout();
            Utils.showToast('Logged out successfully', 'success');
            window.location.href = '../index.html';
        } catch (error) {
            console.error('Logout error:', error);
        }
    },

    /**
     * Update navigation UI based on auth state
     */
    updateNavUI() {
        const user = this.getCurrentUser();
        const loggedIn = this.isLoggedIn();

        const navLogin = document.getElementById('navLogin');
        const navRegister = document.getElementById('navRegister');
        const navUser = document.getElementById('navUser');
        const navAdmin = document.getElementById('navAdmin');
        const userName = document.getElementById('userName');
        const heroSection = document.getElementById('heroSection');
        const mainContent = document.getElementById('mainContent');

        if (loggedIn && user) {
            if (navLogin) navLogin.style.display = 'none';
            if (navRegister) navRegister.style.display = 'none';
            if (navUser) navUser.style.display = 'block';
            if (userName) userName.textContent = user.fullName || user.email;
            if (navAdmin && user.role === 'Admin') navAdmin.style.display = 'block';
            
            // Hide hero section for logged in users
            if (heroSection) heroSection.style.display = 'none';
        } else {
            if (navLogin) navLogin.style.display = 'block';
            if (navRegister) navRegister.style.display = 'block';
            if (navUser) navUser.style.display = 'none';
            if (navAdmin) navAdmin.style.display = 'none';
            
            // Show hero section for logged out users
            if (heroSection) heroSection.style.display = 'block';
        }
    },

    /**
     * Require authentication
     */
    requireAuth() {
        if (!this.isLoggedIn()) {
            window.location.href = 'login.html';
            return false;
        }
        return true;
    },

    /**
     * Require admin role
     */
    requireAdmin() {
        if (!this.isLoggedIn() || !this.isAdmin()) {
            window.location.href = '../index.html';
            return false;
        }
        return true;
    }
};

// Maintenance Request Functions
const Maintenance = {
    /**
     * Create new request
     */
    async createRequest(formData) {
        try {
            Utils.showLoader();
            const response = await api.maintenance.createRequest(formData);
            
            if (response.success) {
                Utils.showToast('Request created successfully!', 'success');
                setTimeout(() => {
                    window.location.href = 'my-requests.html';
                }, 1500);
            } else {
                Utils.showToast(response.message || 'Failed to create request', 'error');
            }
        } catch (error) {
            console.error('Create request error:', error);
            Utils.showToast(error.message || 'Failed to create request', 'error');
        } finally {
            Utils.hideLoader();
        }
    },

    /**
     * Get user's requests
     */
    async getMyRequests() {
        try {
            Utils.showLoader();
            const response = await api.maintenance.getMyRequests();
            
            if (response.success) {
                return response.data || [];
            } else {
                Utils.showToast('Failed to load requests', 'error');
                return [];
            }
        } catch (error) {
            console.error('Get requests error:', error);
            Utils.showToast('Failed to load requests', 'error');
            return [];
        } finally {
            Utils.hideLoader();
        }
    },

    /**
     * Get single request
     */
    async getRequest(id) {
        try {
            const response = await api.maintenance.getRequest(id);
            
            if (response.success) {
                return response.data;
            } else {
                Utils.showToast('Request not found', 'error');
                return null;
            }
        } catch (error) {
            console.error('Get request error:', error);
            Utils.showToast('Failed to load request', 'error');
            return null;
        }
    },

    /**
     * Cancel request
     */
    async cancelRequest(id) {
        if (!confirm('Are you sure you want to cancel this request?')) return;
        
        try {
            Utils.showLoader();
            const response = await api.maintenance.cancelRequest(id);
            
            if (response.success) {
                Utils.showToast('Request cancelled successfully', 'success');
                setTimeout(() => {
                    window.location.reload();
                }, 1500);
            } else {
                Utils.showToast(response.message || 'Failed to cancel request', 'error');
            }
        } catch (error) {
            console.error('Cancel request error:', error);
            Utils.showToast(error.message || 'Failed to cancel request', 'error');
        } finally {
            Utils.hideLoader();
        }
    },

    /**
     * Render requests table
     */
    renderRequestsTable(requests, containerId) {
        const container = document.getElementById(containerId);
        if (!container) return;

        if (!requests || requests.length === 0) {
            container.innerHTML = `
                <div class="text-center py-5">
                    <i class="fas fa-clipboard-list fa-4x text-muted mb-3"></i>
                    <h4 class="text-muted">No requests found</h4>
                    <p class="text-muted">You haven't submitted any maintenance requests yet.</p>
                    <a href="new-request.html" class="btn btn-primary">Submit Request</a>
                </div>
            `;
            return;
        }

        let tableHtml = `
            <div class="table-responsive">
                <table class="table table-hover">
                    <thead>
                        <tr>
                            <th>ID</th>
                            <th>Title</th>
                            <th>Category</th>
                            <th>Priority</th>
                            <th>Status</th>
                            <th>Created</th>
                            <th>Actions</th>
                        </tr>
                    </thead>
                    <tbody>
        `;

        requests.forEach(request => {
            tableHtml += `
                <tr>
                    <td>#${request.id}</td>
                    <td>
                        <a href="request-details.html?id=${request.id}" class="text-decoration-none">
                            ${Utils.escapeHtml(request.title)}
                        </a>
                    </td>
                    <td>${request.category}</td>
                    <td>${Utils.getPriorityBadge(request.priority)}</td>
                    <td>${Utils.getStatusBadge(request.status)}</td>
                    <td>${Utils.formatRelativeTime(request.createdAt)}</td>
                    <td>
                        <a href="request-details.html?id=${request.id}" class="btn btn-sm btn-outline-primary">
                            <i class="fas fa-eye"></i>
                        </a>
                    </td>
                </tr>
            `;
        });

        tableHtml += `
                    </tbody>
                </table>
            </div>
        `;

        container.innerHTML = tableHtml;
    },

    /**
     * Render request details
     */
    renderRequestDetails(request, containerId) {
        const container = document.getElementById(containerId);
        if (!container || !request) return;

        const statusClass = request.status.toLowerCase().replace(/[^a-z]/g, '');
        
        container.innerHTML = `
            <div class="card">
                <div class="card-header d-flex justify-content-between align-items-center">
                    <h4 class="mb-0">Request #${request.id}</h4>
                    <div>
                        ${Utils.getPriorityBadge(request.priority)}
                        ${Utils.getStatusBadge(request.status)}
                    </div>
                </div>
                <div class="card-body">
                    <div class="row mb-4">
                        <div class="col-md-6">
                            <h6 class="text-muted">Title</h6>
                            <p class="fw-bold">${Utils.escapeHtml(request.title)}</p>
                        </div>
                        <div class="col-md-6">
                            <h6 class="text-muted">Category</h6>
                            <p>${request.category}</p>
                        </div>
                    </div>
                    
                    <div class="row mb-4">
                        <div class="col-md-6">
                            <h6 class="text-muted">Location</h6>
                            <p>${request.location || 'Not specified'}</p>
                        </div>
                        <div class="col-md-6">
                            <h6 class="text-muted">Submitted By</h6>
                            <p>${Utils.escapeHtml(request.userName)} (${Utils.escapeHtml(request.userEmail)})</p>
                        </div>
                    </div>
                    
                    <div class="mb-4">
                        <h6 class="text-muted">Description</h6>
                        <p>${Utils.escapeHtml(request.description)}</p>
                    </div>
                    
                    ${request.notes ? `
                    <div class="mb-4">
                        <h6 class="text-muted">Notes</h6>
                        <p>${Utils.escapeHtml(request.notes)}</p>
                    </div>
                    ` : ''}
                    
                    <div class="row">
                        <div class="col-md-4">
                            <h6 class="text-muted">Created</h6>
                            <p>${Utils.formatDate(request.createdAt)}</p>
                        </div>
                        <div class="col-md-4">
                            <h6 class="text-muted">Last Updated</h6>
                            <p>${Utils.formatDate(request.updatedAt)}</p>
                        </div>
                        <div class="col-md-4">
                            <h6 class="text-muted">Completed</h6>
                            <p>${request.completedAt ? Utils.formatDate(request.completedAt) : 'Not completed'}</p>
                        </div>
                    </div>
                    
                    ${request.status === 'Pending' || request.status === 'InProgress' ? `
                    <div class="mt-4">
                        <button class="btn btn-danger" onclick="Maintenance.cancelRequest(${request.id})">
                            <i class="fas fa-times me-2"></i>Cancel Request
                        </button>
                    </div>
                    ` : ''}
                    
                    ${request.status === 'Completed' && !request.rating ? `
                    <div class="mt-4">
                        <button class="btn btn-primary" data-bs-toggle="modal" data-bs-target="#feedbackModal">
                            <i class="fas fa-star me-2"></i>Submit Feedback
                        </button>
                    </div>
                    ` : ''}
                </div>
            </div>
        `;
    }
};

// Utility to escape HTML
Utils.escapeHtml = function(text) {
    if (!text) return '';
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
};

// Export functions to global scope
window.Utils = Utils;
window.Auth = Auth;
window.Maintenance = Maintenance;
window.logout = Auth.logout;

// Initialize on page load
document.addEventListener('DOMContentLoaded', () => {
    Auth.updateNavUI();
});

