"use client";

import {
  createContext,
  useContext,
  useState,
  ReactNode,
} from "react";
import Cookies from "js-cookie";
import { AuthResponse, UserRole } from "@/types";

interface AuthContextValue {
  user: AuthResponse | null;
  token: string | null;
  login: (data: AuthResponse) => void;
  logout: () => void;
  isLoading: false;
  hasRole: (...roles: UserRole[]) => boolean;
}

const AuthContext = createContext<AuthContextValue | null>(null);

const USER_KEY  = "bb_user";
const TOKEN_KEY = "bb_token";

function loadUser(): AuthResponse | null {
  if (typeof window === "undefined") return null;
  try {
    const raw = localStorage.getItem(USER_KEY);
    if (raw) return JSON.parse(raw) as AuthResponse;
  } catch { /* ignore */ }
  return null;
}

function loadToken(): string | null {
  if (typeof window === "undefined") return null;
  return localStorage.getItem(TOKEN_KEY);
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user,  setUser]  = useState<AuthResponse | null>(() => loadUser());
  const [token, setToken] = useState<string | null>(() => loadToken());

  const login = (data: AuthResponse) => {
    const token  = data.accessToken;
    const stored = { ...data, token };          // keep alias for convenience
    localStorage.setItem(USER_KEY,  JSON.stringify(stored));
    localStorage.setItem(TOKEN_KEY, token);
    // Keep token in cookie for axios interceptor
    const expires = new Date(data.expiresAt);
    Cookies.set("token", token, { expires, sameSite: "strict" });
    setUser(stored);
    setToken(token);
  };

  const logout = () => {
    localStorage.removeItem(USER_KEY);
    localStorage.removeItem(TOKEN_KEY);
    Cookies.remove("token");
    setUser(null);
    setToken(null);
  };

  const hasRole = (...roles: UserRole[]) =>
    !!user && roles.includes(user.role);

  return (
    <AuthContext.Provider value={{ user, token, login, logout, isLoading: false, hasRole }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error("useAuth must be used within AuthProvider");
  return ctx;
}
