const BASE_URL = "http://localhost:5016";

export interface ApiError {
  message: string;
  status: number;
}

export async function apiFetch<T>(
  path: string,
  options: RequestInit = {},
  token?: string
): Promise<T> {
  const headers = new Headers(options.headers);

  headers.set("Content-Type", "application/json");
  if (token) {
    headers.set("Authorization", `Bearer ${token}`);
  }

  const res = await fetch(`${BASE_URL}${path}`, {
    ...options,
    headers,
  });

  if (!res.ok) {
    const text = await res.text().catch(() => "");
    let message = text || `Error HTTP ${res.status}`;
    
    try {
      const json = JSON.parse(text);
      message = json.message || json.error || json.title || message;
    } catch {
    }
    
    const error: ApiError = { message, status: res.status };
    throw error;
  }

  const text = await res.text();
  if (!text) {
    return {} as T;
  }

  return JSON.parse(text) as T;
}

export interface LoginResponse {
  token: string;
  email: string;
  fullName: string;
  role: string;
}

export interface LoanResponse {
  id: string;
  userId: string;
  userName: string;
  amount: number;
  termInMonths: number;
  purpose: string;
  status: "Pending" | "Approved" | "Rejected";
  createdAt: string;
  approvedAt: string | null;
  rejectedAt: string | null;
  rejectionReason: string | null;
}

export const api = {
  auth: {
    login: (email: string, password: string) =>
      apiFetch<LoginResponse>("/api/auth/login", {
        method: "POST",
        body: JSON.stringify({ email, password }),
      }),
    register: (email: string, password: string, fullName: string) =>
      apiFetch<LoginResponse>("/api/auth/register", {
        method: "POST",
        body: JSON.stringify({ email, password, fullName }),
      }),
  },

  loans: {
    create: (amount: number, termInMonths: number, purpose: string, token: string) =>
      apiFetch<LoanResponse>(
        "/api/loans",
        {
          method: "POST",
          body: JSON.stringify({ amount, termInMonths, purpose }),
        },
        token
      ),

    getMyLoans: (token: string) =>
      apiFetch<LoanResponse[]>("/api/loans/my", { method: "GET" }, token),

    getAdminLoans: (token: string) =>
      apiFetch<LoanResponse[]>("/api/loans/admin", { method: "GET" }, token),

    approve: (loanId: string, token: string) =>
      apiFetch<LoanResponse>(
        `/api/loans/${loanId}/approve`,
        { method: "POST" },
        token
      ),

    reject: (loanId: string, reason: string, token: string) =>
      apiFetch<LoanResponse>(
        `/api/loans/${loanId}/reject`,
        {
          method: "POST",
          body: JSON.stringify({ reason }),
        },
        token
      ),
  },
};
