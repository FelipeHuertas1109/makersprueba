"use client";

import { useState, useCallback } from "react";
import useSWR from "swr";
import { api, type LoanResponse } from "@/lib/apiClient";
import { getToken } from "@/lib/storage";

export interface UseMyLoansReturn {
  loans: LoanResponse[];
  isLoading: boolean;
  error: string | null;
  refresh: () => Promise<void>;
  createLoan: (amount: number, termInMonths: number, purpose: string) => Promise<LoanResponse>;
  isCreating: boolean;
}

const CACHE_KEY = "my-loans";

async function fetcher(): Promise<LoanResponse[]> {
  const token = getToken();
  if (!token) return [];
  return api.loans.getMyLoans(token);
}

export function useMyLoans(): UseMyLoansReturn {
  const [isCreating, setIsCreating] = useState(false);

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

  const createLoan = useCallback(
    async (amount: number, termInMonths: number, purpose: string): Promise<LoanResponse> => {
      const token = getToken();
      if (!token) throw new Error("No autenticado");

      setIsCreating(true);

      try {
        const newLoan = await api.loans.create(amount, termInMonths, purpose, token);
        
        await mutate((current) => [newLoan, ...(current || [])], {
          revalidate: false,
        });
        
        return newLoan;
      } finally {
        setIsCreating(false);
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
    createLoan,
    isCreating,
  };
}
