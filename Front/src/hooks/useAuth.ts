"use client";

import { useState, useCallback, useEffect } from "react";
import { useRouter } from "next/navigation";
import { api, type LoginResponse } from "@/lib/apiClient";
import { setAuth, clearAuth, getToken, getUser, type StoredUser } from "@/lib/storage";
import { isTokenExpired } from "@/lib/auth";

export interface UseAuthReturn {
  user: StoredUser | null;
  isLoading: boolean;
  error: string | null;
  login: (email: string, password: string) => Promise<void>;
  register: (email: string, password: string, fullName: string) => Promise<void>;
  logout: () => void;
  isAuthenticated: boolean;
}

export function useAuth(): UseAuthReturn {
  const router = useRouter();
  const [user, setUser] = useState<StoredUser | null>(null);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [isAuthenticated, setIsAuthenticated] = useState(false);

  useEffect(() => {
    const token = getToken();
    const storedUser = getUser();

    if (token && storedUser && !isTokenExpired(token)) {
      setUser(storedUser);
      setIsAuthenticated(true);
    } else if (token) {
      clearAuth();
    }
  }, []);

  const login = useCallback(
    async (email: string, password: string) => {
      setIsLoading(true);
      setError(null);

      try {
        const response: LoginResponse = await api.auth.login(email, password);

        const userData: StoredUser = {
          email: response.email,
          fullName: response.fullName,
          role: response.role,
        };

        setAuth(response.token, userData);
        setUser(userData);
        setIsAuthenticated(true);

        const target = response.role === "Admin" ? "/admin" : "/user";
        router.push(target);
      } catch (err) {
        const message =
          err instanceof Error
            ? err.message
            : (err as { message?: string })?.message || "Error al iniciar sesión";
        setError(message);
        throw err;
      } finally {
        setIsLoading(false);
      }
    },
    [router]
  );

  const register = useCallback(
    async (email: string, password: string, fullName: string) => {
      setIsLoading(true);
      setError(null);

      try {
        const response: LoginResponse = await api.auth.register(email, password, fullName);

        const userData: StoredUser = {
          email: response.email,
          fullName: response.fullName,
          role: response.role,
        };

        setAuth(response.token, userData);
        setUser(userData);
        setIsAuthenticated(true);

        const target = response.role === "Admin" ? "/admin" : "/user";
        router.push(target);
      } catch (err) {
        const message =
          err instanceof Error
            ? err.message
            : (err as { message?: string })?.message || "Error al registrar usuario";
        setError(message);
        throw err;
      } finally {
        setIsLoading(false);
      }
    },
    [router]
  );

  const logout = useCallback(() => {
    clearAuth();
    setUser(null);
    setIsAuthenticated(false);
    router.push("/login");
  }, [router]);

  return {
    user,
    isLoading,
    error,
    login,
    register,
    logout,
    isAuthenticated,
  };
}
