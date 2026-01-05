export const TOKEN_KEY = "makers_token";
export const ROLE_KEY = "makers_role";
export const USER_KEY = "makers_user";

export interface StoredUser {
  email: string;
  fullName: string;
  role: string;
}

export function setAuth(token: string, user: StoredUser) {
  if (typeof window === "undefined") return;

  localStorage.setItem(TOKEN_KEY, token);
  localStorage.setItem(ROLE_KEY, user.role);
  localStorage.setItem(USER_KEY, JSON.stringify(user));

  document.cookie = `makers_token=${token}; path=/; SameSite=Lax`;
  document.cookie = `makers_role=${user.role}; path=/; SameSite=Lax`;
}

export function clearAuth() {
  if (typeof window === "undefined") return;

  localStorage.removeItem(TOKEN_KEY);
  localStorage.removeItem(ROLE_KEY);
  localStorage.removeItem(USER_KEY);

  document.cookie = "makers_token=; Max-Age=0; path=/";
  document.cookie = "makers_role=; Max-Age=0; path=/";
}

export function getToken(): string | null {
  if (typeof window === "undefined") return null;
  return localStorage.getItem(TOKEN_KEY);
}

export function getRole(): string | null {
  if (typeof window === "undefined") return null;
  return localStorage.getItem(ROLE_KEY);
}

export function getUser(): StoredUser | null {
  if (typeof window === "undefined") return null;
  const stored = localStorage.getItem(USER_KEY);
  if (!stored) return null;
  try {
    return JSON.parse(stored);
  } catch {
    return null;
  }
}

export function isAuthenticated(): boolean {
  return !!getToken();
}

export function isAdmin(): boolean {
  return getRole() === "Admin";
}
