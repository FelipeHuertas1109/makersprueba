"use client";

import { useState, FormEvent } from "react";
import { useAuth } from "@/hooks/useAuth";
import Link from "next/link";

export default function LoginPage() {
  const { login, isLoading, error } = useAuth();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    try {
      await login(email, password);
    } catch {
    }
  };

  return (
    <div className="container" style={{ marginTop: "50px" }}>
      <div className="card" style={{ maxWidth: "400px", margin: "0 auto" }}>
        <h2>Iniciar Sesión</h2>
        <p>Ingrese sus credenciales para acceder</p>

        {error && <div className="error">{error}</div>}

        <form onSubmit={handleSubmit}>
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
              placeholder="Contraseña"
              required
            />
          </div>

          <button type="submit" className="btn btn-black" style={{ width: "100%" }} disabled={isLoading}>
            {isLoading ? "Cargando..." : "Ingresar"}
          </button>
        </form>

        <div style={{ marginTop: "20px", textAlign: "center" }}>
          <p>
            ¿No tienes una cuenta?{" "}
            <Link href="/register" style={{ color: "#000", textDecoration: "underline" }}>
              Regístrate
            </Link>
          </p>
        </div>
      </div>
    </div>
  );
}
