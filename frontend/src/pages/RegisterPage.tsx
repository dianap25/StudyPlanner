import { useState, type FormEvent, type ChangeEvent } from "react";
import { Link } from "react-router-dom";

export default function RegisterPage() {
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");

    const handleRegister = async (e: FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        setError("");

        try {
            const response = await fetch("https://localhost:5001/api/auth/register", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ email, password }),
            });

            const data = await response.json().catch(() => null);

            if (!response.ok) {
                if (Array.isArray(data)) {
                    setError(data.map((item: { description: string }) => item.description).join(" | "));
                } else if (data?.title) {
                    setError(data.title);
                } else {
                    setError("Registration failed");
                }
                return;
            }

            localStorage.setItem("token", data.token);
            alert("Registration successful!");
        } catch (err) {
            console.error(err);
            setError("Network error");
        }
    };

    const handleEmailChange = (e: ChangeEvent<HTMLInputElement>) => {
        setEmail(e.target.value);
    };

    const handlePasswordChange = (e: ChangeEvent<HTMLInputElement>) => {
        setPassword(e.target.value);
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
                        onChange={handleEmailChange}
                        className="auth-input"
                        required
                    />

                    <input
                        type="password"
                        placeholder="Password"
                        value={password}
                        onChange={handlePasswordChange}
                        className="auth-input"
                        required
                    />

                    <button type="submit" className="btn btn-primary">
                        Register
                    </button>
                </form>

                <p className="auth-footer">
                    Already have an account? <Link to="/">Login</Link>
                </p>
            </div>
        </div>
    );
}
