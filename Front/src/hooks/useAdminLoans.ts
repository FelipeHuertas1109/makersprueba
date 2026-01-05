"use client";

import { useState, useCallback } from "react";
import useSWR from "swr";
import { api, type LoanResponse } from "@/lib/apiClient";
import { getToken } from "@/lib/storage";

export interface UseAdminLoansReturn {
  loans: LoanResponse[];
  isLoading: boolean;
  error: string | null;
  refresh: () => Promise<void>;
  approveLoan: (loanId: string) => Promise<void>;
  rejectLoan: (loanId: string, reason: string) => Promise<void>;
  isProcessing: string | null;
}

const CACHE_KEY = "admin-loans";

async function fetcher(): Promise<LoanResponse[]> {
  const token = getToken();
  if (!token) return [];
  return api.loans.getAdminLoans(token);
}

export function useAdminLoans(): UseAdminLoansReturn {
  const [isProcessing, setIsProcessing] = useState<string | null>(null);

  const { data, error, isLoading, mutate } = useSWR<LoanResponse[]>(
    CACHE_KEY,
    fetcher,
    {
      revalidateOnFocus: false,
      revalidateOnReconnect: true,
      dedupingInterval: 30000,
      refreshInterval: 0,
    }
  );

  const refresh = useCallback(async () => {
    await mutate();
  }, [mutate]);

  const approveLoan = useCallback(
    async (loanId: string) => {
      const token = getToken();
      if (!token) throw new Error("No autenticado");

      setIsProcessing(loanId);

      try {
        const updated = await api.loans.approve(loanId, token);

        await mutate(
          (current) =>
            current?.map((loan) => (loan.id === loanId ? updated : loan)),
          { revalidate: false }
        );
      } finally {
        setIsProcessing(null);
      }
    },
    [mutate]
  );

  const rejectLoan = useCallback(
    async (loanId: string, reason: string) => {
      const token = getToken();
      if (!token) throw new Error("No autenticado");

      setIsProcessing(loanId);

      try {
        const updated = await api.loans.reject(loanId, reason, token);

        await mutate(
          (current) =>
            current?.map((loan) => (loan.id === loanId ? updated : loan)),
          { revalidate: false }
        );
      } finally {
        setIsProcessing(null);
      }
    },
    [mutate]
  );

  const errorMessage = error
    ? error instanceof Error
      ? error.message
      : (error as { message?: string })?.message || "Error al cargar préstamos"
    : null;

  return {
    loans: data || [],
    isLoading,
    error: errorMessage,
    refresh,
    approveLoan,
    rejectLoan,
    isProcessing,
  };
}
