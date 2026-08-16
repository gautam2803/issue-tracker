import { createContext, useContext, useState, useCallback } from 'react';
import { loginUser, registerUser } from '../api/issuesApi';

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => {
    const token = localStorage.getItem('token');
    const username = localStorage.getItem('username');
    const role = localStorage.getItem('role');
    return token ? { token, username, role } : null;
  });

  const persistSession = (data) => {
    localStorage.setItem('token', data.token);
    localStorage.setItem('username', data.username);
    localStorage.setItem('role', data.role);
    setUser({ token: data.token, username: data.username, role: data.role });
  };

  const login = useCallback(async (username, password) => {
    const response = await loginUser({ username, password });
    persistSession(response.data);
    return response.data;
  }, []);

  const register = useCallback(async (username, email, password) => {
    const response = await registerUser({ username, email, password });
    persistSession(response.data);
    return response.data;
  }, []);

  const logout = useCallback(() => {
    localStorage.removeItem('token');
    localStorage.removeItem('username');
    localStorage.removeItem('role');
    setUser(null);
  }, []);

  // Developer and Admin can change status / assign issues; Reporter cannot.
  const canManageWorkflow = user?.role === 'Developer' || user?.role === 'Admin';
  const isAdmin = user?.role === 'Admin';

  return (
    <AuthContext.Provider value={{ user, login, register, logout, canManageWorkflow, isAdmin }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used within an AuthProvider');
  return ctx;
}
