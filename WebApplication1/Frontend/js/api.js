/**
 * API Configuration and Client
 * Handles all HTTP requests to the backend API
 */

const API_BASE_URL = 'http://localhost:5000/api';

// API Client Class
class ApiClient {
    constructor() {
        this.baseUrl = API_BASE_URL;
    }

    /**
     * Get stored auth token
     */
    getToken() {
        return localStorage.getItem('authToken') || sessionStorage.getItem('authToken');
    }

    /**
     * Get auth headers
     */
    getHeaders() {
        const headers = {
            'Content-Type': 'application/json'
        };
        const token = this.getToken();
        if (token) {
            headers['Authorization'] = `Bearer ${token}`;
        }
        return headers;
    }

    /**
     * Generic GET request
     */
    async get(endpoint) {
        try {
            const response = await fetch(`${this.baseUrl}${endpoint}`, {
                method: 'GET',
                headers: this.getHeaders()
            });

            return this.handleResponse(response);
        } catch (error) {
            console.error('API GET Error:', error);
            throw new Error('Network error occurred');
        }
    }

    /**
     * Generic POST request
     */
    async post(endpoint, data) {
        try {
            const response = await fetch(`${this.baseUrl}${endpoint}`, {
                method: 'POST',
                headers: this.getHeaders(),
                body: JSON.stringify(data)
            });

            return this.handleResponse(response);
        } catch (error) {
            console.error('API POST Error:', error);
            throw new Error('Network error occurred');
        }
    }

    /**
     * Generic PUT request
     */
    async put(endpoint, data) {
        try {
            const response = await fetch(`${this.baseUrl}${endpoint}`, {
                method: 'PUT',
                headers: this.getHeaders(),
                body: JSON.stringify(data)
            });

            return this.handleResponse(response);
        } catch (error) {
            console.error('API PUT Error:', error);
            throw new Error('Network error occurred');
        }
    }

    /**
     * Generic DELETE request
     */
    async delete(endpoint) {
        try {
            const response = await fetch(`${this.baseUrl}${endpoint}`, {
                method: 'DELETE',
                headers: this.getHeaders()
            });

            return this.handleResponse(response);
        } catch (error) {
            console.error('API DELETE Error:', error);
            throw new Error('Network error occurred');
        }
    }

    /**
     * Handle API response
     */
    async handleResponse(response) {
        const contentType = response.headers.get('content-type');
        const data = contentType && contentType.includes('application/json') 
            ? await response.json() 
            : await response.text();

        if (!response.ok) {
            const error = new Error(data.message || 'Request failed');
            error.status = response.status;
            error.data = data;
            throw error;
        }

        return data;
    }
}

// Authentication API
class AuthApi {
    constructor() {
        this.client = new ApiClient();
    }

    /**
     * Register new user
     */
    async register(userData) {
        return await this.client.post('/auth/register', userData);
    }

    /**
     * Login user
     */
    async login(credentials, rememberMe = false) {
        const response = await this.client.post('/auth/login', credentials);
        if (response.success && response.user) {
            // Store auth info
            if (rememberMe) {
                localStorage.setItem('authToken', response.user.id.toString());
                localStorage.setItem('userData', JSON.stringify(response.user));
            } else {
                sessionStorage.setItem('authToken', response.user.id.toString());
                sessionStorage.setItem('userData', JSON.stringify(response.user));
            }
        }
        return response;
    }

    /**
     * Logout user
     */
    async logout() {
        try {
            await this.client.post('/auth/logout', {});
        } catch (e) {
            // Ignore logout errors
        }
        localStorage.removeItem('authToken');
        localStorage.removeItem('userData');
        sessionStorage.removeItem('authToken');
        sessionStorage.removeItem('userData');
    }

    /**
     * Get current user
     */
    async getCurrentUser() {
        return await this.client.get('/auth/me');
    }

    /**
     * Update profile
     */
    async updateProfile(profileData) {
        return await this.client.put('/auth/profile', profileData);
    }

    /**
     * Change password
     */
    async changePassword(passwordData) {
        return await this.client.post('/auth/change-password', passwordData);
    }

    /**
     * Check if user is logged in
     */
    isLoggedIn() {
        return !!this.getToken();
    }

    /**
     * Get current user data
     */
    getUserData() {
        const userData = localStorage.getItem('userData') || sessionStorage.getItem('userData');
        return userData ? JSON.parse(userData) : null;
    }

    /**
     * Get user token
     */
    getToken() {
        return localStorage.getItem('authToken') || sessionStorage.getItem('authToken');
    }

    /**
     * Check if user is admin
     */
    isAdmin() {
        const userData = this.getUserData();
        return userData && userData.role === 'Admin';
    }
}

// Maintenance Requests API
class MaintenanceApi {
    constructor() {
        this.client = new ApiClient();
    }

    /**
     * Create new maintenance request
     */
    async createRequest(requestData) {
        return await this.client.post('/maintenance', requestData);
    }

    /**
     * Get all requests (admin)
     */
    async getAllRequests(filters = {}) {
        const queryParams = new URLSearchParams(filters).toString();
        return await this.client.get(`/maintenance?${queryParams}`);
    }

    /**
     * Get user's requests
     */
    async getMyRequests() {
        return await this.client.get('/maintenance/my-requests');
    }

    /**
     * Get single request
     */
    async getRequest(id) {
        return await this.client.get(`/maintenance/${id}`);
    }

    /**
     * Update request
     */
    async updateRequest(id, requestData) {
        return await this.client.put(`/maintenance/${id}`, requestData);
    }

    /**
     * Cancel request
     */
    async cancelRequest(id) {
        return await this.client.post(`/maintenance/${id}/cancel`, {});
    }

    /**
     * Submit feedback
     */
    async submitFeedback(id, feedback) {
        return await this.client.post(`/maintenance/${id}/feedback`, feedback);
    }
}

// Admin API
class AdminApi {
    constructor() {
        this.client = new ApiClient();
    }

    /**
     * Get all users
     */
    async getAllUsers() {
        return await this.client.get('/admin/users');
    }

    /**
     * Update user status
     */
    async updateUserStatus(userId, isActive) {
        return await this.client.put(`/admin/users/${userId}/status`, { isActive });
    }

    /**
     * Get all requests
     */
    async getAllRequests(filters = {}) {
        const queryParams = new URLSearchParams(filters).toString();
        return await this.client.get(`/admin/requests?${queryParams}`);
    }

    /**
     * Update request status
     */
    async updateRequestStatus(requestId, statusData) {
        return await this.client.put(`/admin/requests/${requestId}/status`, statusData);
    }

    /**
     * Assign request
     */
    async assignRequest(requestId, userId) {
        return await this.client.post(`/admin/requests/${requestId}/assign`, { assignedToUserId: userId });
    }

    /**
     * Get statistics
     */
    async getStatistics() {
        return await this.client.get('/admin/statistics');
    }

    /**
     * Get top users
     */
    async getTopUsers(count = 10) {
        return await this.client.get(`/admin/users/top?count=${count}`);
    }

    /**
     * Get recent activities
     */
    async getRecentActivities(count = 50) {
        return await this.client.get(`/admin/activities?count=${count}`);
    }
}

// Export API instances
const api = {
    auth: new AuthApi(),
    maintenance: new MaintenanceApi(),
    admin: new AdminApi()
};

// Export for use in other files
if (typeof module !== 'undefined' && module.exports) {
    module.exports = { api, ApiClient, AuthApi, MaintenanceApi, AdminApi };
}

