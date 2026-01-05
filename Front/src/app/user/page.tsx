"use client";

import { useState, FormEvent } from "react";
import { useAuth } from "@/hooks/useAuth";
import { useMyLoans } from "@/hooks/useMyLoans";

export default function UserPage() {
  const { user, logout } = useAuth();
  const { loans, isLoading, createLoan, isCreating, error } = useMyLoans();
  
  const [amount, setAmount] = useState("");
  const [termInMonths, setTermInMonths] = useState("12");
  const [purpose, setPurpose] = useState("");
  const [success, setSuccess] = useState(false);

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    try {
      await createLoan(parseFloat(amount), parseInt(termInMonths), purpose || "Préstamo personal");
      setAmount("");
      setTermInMonths("12");
      setPurpose("");
      setSuccess(true);
      setTimeout(() => setSuccess(false), 3000);
    } catch {
    }
  };

  const getStatusClass = (status: string) => {
    switch (status) {
      case "Approved": return "status-aprobado";
      case "Rejected": return "status-rechazado";
      default: return "status-pendiente";
    }
  };

  const getStatusText = (status: string) => {
    switch (status) {
      case "Approved": return "aprobado";
      case "Rejected": return "rechazado";
      default: return "pendiente";
    }
  };

  return (
    <div>
      <div className="header">
        <h1>Bienvenido, {user?.fullName || "Usuario"}</h1>
        <button onClick={logout} className="btn btn-black">Cerrar Sesión</button>
      </div>

      <div className="container">
        <div className="tabs">
          <button className="btn btn-outline">Préstamos</button>
        </div>

        <div className="card">
          <h2>Solicitar Préstamo</h2>
          <p>Ingrese el monto y plazo que desea solicitar</p>

          {error && <div className="error">{error}</div>}
          {success && <div className="success">¡Préstamo solicitado!</div>}

          <form onSubmit={handleSubmit}>
            <div className="form-group">
              <label>Monto ($)</label>
              <input
                type="number"
                value={amount}
                onChange={(e) => setAmount(e.target.value)}
                placeholder="Ej: 5000"
                min="1"
                required
              />
            </div>

            <div className="form-group">
              <label>Plazo (meses)</label>
              <select 
                value={termInMonths} 
                onChange={(e) => setTermInMonths(e.target.value)}
                style={{ width: "100%", padding: "10px", border: "1px solid #ddd", borderRadius: "6px", fontSize: "14px" }}
              >
                <option value="6">6 meses</option>
                <option value="12">12 meses</option>
                <option value="24">24 meses</option>
                <option value="36">36 meses</option>
                <option value="48">48 meses</option>
                <option value="60">60 meses</option>
              </select>
            </div>

            <div className="form-group">
              <label>Propósito</label>
              <input
                type="text"
                value={purpose}
                onChange={(e) => setPurpose(e.target.value)}
                placeholder="Ej: Préstamo personal"
                maxLength={500}
              />
            </div>

            <button type="submit" className="btn btn-black" disabled={isCreating}>
              {isCreating ? "Enviando..." : "Solicitar Préstamo"}
            </button>
          </form>
        </div>

        <div className="card">
          <h2>Mis Préstamos</h2>

          {isLoading ? (
            <p>Cargando...</p>
          ) : loans.length === 0 ? (
            <p>No tienes préstamos</p>
          ) : (
            <div>
              {loans.map((loan) => (
                <div key={loan.id} style={{ padding: "10px 0", borderBottom: "1px solid #eee" }}>
                  <div>
                    <strong>${loan.amount.toLocaleString()}</strong> - {loan.termInMonths} meses
                  </div>
                  <div style={{ fontSize: "13px", color: "#666" }}>
                    {loan.purpose} - <span className={`status ${getStatusClass(loan.status)}`}>{getStatusText(loan.status)}</span>
                  </div>
                  {loan.rejectionReason && <div style={{ fontSize: "12px", color: "#dc3545" }}>Razón: {loan.rejectionReason}</div>}
                </div>
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
