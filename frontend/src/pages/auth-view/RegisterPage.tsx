import { useState, type FormEvent } from "react";
import { Link, useNavigate } from "react-router-dom";
import { apiPost } from "../../api";
import { type AxiosError } from "axios";

type RegisterResponse = { token: string };


function isRegisterResponse(x: unknown): x is RegisterResponse {
  return (
    typeof x === "object" &&
    x !== null &&
    "token" in x &&
    typeof (x as { token?: unknown }).token === "string"
  );
}

export default function RegisterPage() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [error, setError] = useState("");

  const navigate = useNavigate();

  const handleRegister = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setError("");

    if (password !== confirmPassword) {
      setError("Passwords do not match");
      return;
    }

    try {
      const data = await apiPost<RegisterResponse, { email: string; password: string }>(
        "/auth/register",
        { email, password },
      );


      if (!isRegisterResponse(data)) {
        setError("Backend returned unexpected response (missing token).");
        return;
      }

      localStorage.setItem("token", data.token);
      navigate("/selection");
    } catch (err: unknown) {
      const axiosErr = err as AxiosError<unknown>;
      const resp = axiosErr.response?.data;

      if (Array.isArray(resp)) {
        setError(
          resp
            .map((x: { description?: string }) => x.description ?? "")
            .filter(Boolean)
            .join(" | "),
        );
      } else if (resp && typeof resp === "object" && "title" in resp) {
        setError((resp as { title: string }).title);
      } else {
        setError("Registration failed");
      }
    }
  };

  return (
    <div className="auth-page">
      <div className="auth-card">
        <h2 className="auth-title">Registration</h2>

        {error && <p className="auth-error">{error}</p>}

        <form onSubmit={handleRegister} className="auth-form">
          <input
            type="email"
            placeholder="Email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            className="auth-input"
            required
          />

          <input
            type="password"
            placeholder="Password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            className="auth-input"
            required
          />

          <input
            type="password"
            placeholder="Confirm password"
            value={confirmPassword}
            onChange={(e) => setConfirmPassword(e.target.value)}
            className="auth-input"
            required
          />

          <button type="submit" className="auth-button btn btn-primary">
            Register
          </button>
        </form>

        <p className="auth-footer">
          Already have an account? <Link to="/login">Login</Link>
        </p>
      </div>
    </div>
  );
}
