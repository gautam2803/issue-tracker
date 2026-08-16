import apiClient from './apiClient';

// ---- Auth ----
export const registerUser = (data) => apiClient.post('/auth/register', data);
export const loginUser = (data) => apiClient.post('/auth/login', data);

// ---- Issues ----
export const getIssues = (params) => apiClient.get('/issues', { params });
export const getIssue = (id) => apiClient.get(`/issues/${id}`);
export const createIssue = (data) => apiClient.post('/issues', data);
export const updateIssue = (id, data) => apiClient.put(`/issues/${id}`, data);
export const changeIssueStatus = (id, status) => apiClient.patch(`/issues/${id}/status`, { status });
export const assignIssue = (id, assigneeId) => apiClient.patch(`/issues/${id}/assign`, { assigneeId });
export const deleteIssue = (id) => apiClient.delete(`/issues/${id}`);

// ---- Comments ----
export const getComments = (issueId) => apiClient.get(`/issues/${issueId}/comments`);
export const addComment = (issueId, content) => apiClient.post(`/issues/${issueId}/comments`, { content });
