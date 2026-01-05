"use client";

import { useState } from "react";
import { useAuth } from "@/hooks/useAuth";
import { useAdminLoans } from "@/hooks/useAdminLoans";

export default function AdminPage() {
  const { user, logout } = useAuth();
  const { loans, isLoading, error, approveLoan, rejectLoan, isProcessing } = useAdminLoans();
  
  const [rejectingId, setRejectingId] = useState<string | null>(null);
  const [rejectReason, setRejectReason] = useState("");

  const handleApprove = async (id: string) => {
    try {
      await approveLoan(id);
    } catch {
    }
  };

  const handleReject = async () => {
    if (!rejectingId || !rejectReason.trim()) return;
    try {
      await rejectLoan(rejectingId, rejectReason);
      setRejectingId(null);
      setRejectReason("");
    } catch {
    }
  };

  const getStatusText = (status: string) => {
    switch (status) {
      case "Approved": return "aprobado";
      case "Rejected": return "rechazado";
      default: return "pendiente";
    }
  };

  const getStatusClass = (status: string) => {
    switch (status) {
      case "Approved": return "status-aprobado";
      case "Rejected": return "status-rechazado";
      default: return "status-pendiente";
    }
  };

  return (
    <div>
      <div className="header">
        <h1>Hola, {user?.fullName || "Admin"}</h1>
        <button onClick={logout} className="btn btn-black">Cerrar Sesión</button>
      </div>

      <div className="container">
        <div className="card">
          <h2>Gestionar Solicitudes de Préstamos</h2>

          {error && <div className="error">{error}</div>}

          {isLoading ? (
            <p>Cargando...</p>
          ) : loans.length === 0 ? (
            <p>No hay préstamos</p>
          ) : (
            <div>
              {loans.map((loan) => (
                <div key={loan.id} className="loan-item">
                  <div className="info">
                    <div><strong>{loan.userName}</strong></div>
                    <div>
                      Monto: <strong>${loan.amount.toLocaleString()}</strong> - 
                      Plazo: <strong>{loan.termInMonths} meses</strong>
                    </div>
                    <div style={{ fontSize: "13px", color: "#666" }}>
                      {loan.purpose}
                    </div>
                    <div>
                      Estado: <span className={`status ${getStatusClass(loan.status)}`}>{getStatusText(loan.status)}</span>
                    </div>
                    {loan.rejectionReason && <div style={{ fontSize: "12px", color: "#dc3545" }}>Razón: {loan.rejectionReason}</div>}
                  </div>
                  
                  {loan.status === "Pending" && (
                    <div className="actions">
                      <button 
                        className="btn btn-outline" 
                        onClick={() => handleApprove(loan.id)}
                        disabled={isProcessing === loan.id}
                      >
                        {isProcessing === loan.id ? "..." : "Aprobar"}
                      </button>
                      <button 
                        className="btn btn-danger" 
                        onClick={() => setRejectingId(loan.id)}
                        disabled={isProcessing === loan.id}
                      >
                        Rechazar
                      </button>
                    </div>
                  )}
                </div>
              ))}
            </div>
          )}
        </div>
      </div>

      {rejectingId && (
        <div className="modal-overlay" onClick={() => setRejectingId(null)}>
          <div className="modal" onClick={(e) => e.stopPropagation()}>
            <h3>Rechazar Préstamo</h3>
            <div className="form-group">
              <label>Razón del rechazo</label>
              <textarea
                value={rejectReason}
                onChange={(e) => setRejectReason(e.target.value)}
                placeholder="Ingrese la razón..."
                rows={3}
              />
            </div>
            <div className="modal-actions">
              <button className="btn btn-outline" onClick={() => setRejectingId(null)}>
                Cancelar
              </button>
              <button 
                className="btn btn-danger" 
                onClick={handleReject}
                disabled={!rejectReason.trim() || !!isProcessing}
              >
                Confirmar
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
