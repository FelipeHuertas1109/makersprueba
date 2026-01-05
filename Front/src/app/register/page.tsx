"use client";

import { useState, FormEvent } from "react";
import { useAuth } from "@/hooks/useAuth";
import Link from "next/link";

export default function RegisterPage() {
  const { register, isLoading, error } = useAuth();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [fullName, setFullName] = useState("");

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    try {
      await register(email, password, fullName);
    } catch {
    }
  };

  return (
    <div className="container" style={{ marginTop: "50px" }}>
      <div className="card" style={{ maxWidth: "400px", margin: "0 auto" }}>
        <h2>Registrarse</h2>
        <p>Cree una cuenta para solicitar préstamos</p>

        {error && <div className="error">{error}</div>}

        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label>Nombre Completo</label>
            <input
              type="text"
              value={fullName}
              onChange={(e) => setFullName(e.target.value)}
              placeholder="Nombre Completo"
              required
              minLength={2}
            />
          </div>

          <div className="form-group">
            <label>Email</label>
            <input
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="Email"
              required
            />
          </div>

          <div className="form-group">
            <label>Contraseña</label>
            <input
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder="Contraseña (mínimo 6 caracteres)"
              required
              minLength={6}
            />
          </div>

          <button type="submit" className="btn btn-black" style={{ width: "100%" }} disabled={isLoading}>
            {isLoading ? "Registrando..." : "Registrarse"}
          </button>
        </form>

        <div style={{ marginTop: "20px", textAlign: "center" }}>
          <p>
            ¿Ya tienes una cuenta?{" "}
            <Link href="/login" style={{ color: "#000", textDecoration: "underline" }}>
              Iniciar Sesión
            </Link>
          </p>
        </div>
      </div>
    </div>
  );
}

