import { useState, type FormEvent, type ChangeEvent } from "react";
import { useNavigate } from "react-router-dom";

export default function ChangePasswordPage() {
    const [oldPassword, setOldPassword] = useState("");
    const [newPassword, setNewPassword] = useState("");
    const [confirmNewPassword, setConfirmNewPassword] = useState("");
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");

    const navigate = useNavigate();

    const handleSubmit = async (e: FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        setError("");
        setSuccess("");


        if (newPassword !== confirmNewPassword) {
            setError("New passwords do not match");
            return;
        }

        const token = localStorage.getItem("token");
        if (!token) {
            setError("You are not authenticated");
            return;
        }

        const response = await fetch("https://localhost:5001/api/settings/change-password", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${token}`,
            },
            body: JSON.stringify({
                oldPassword: oldPassword,
                newPassword: newPassword,
            }),
        });
        if (response.ok) {
            setSuccess("Password changed successfully");
            setOldPassword("");
            setNewPassword("");
            setConfirmNewPassword("");
            return;
        }
        navigate("/home")
    };

    const handleOldPasswordChange = (e: ChangeEvent<HTMLInputElement>) =>
        setOldPassword(e.target.value);

    const handleNewPasswordChange = (e: ChangeEvent<HTMLInputElement>) =>
        setNewPassword(e.target.value);

    const handleConfirmNewPasswordChange = (e: ChangeEvent<HTMLInputElement>) =>
        setConfirmNewPassword(e.target.value);

    return (
        <div className="auth-page">
            <div className="auth-card">
                <h2 className="auth-title">Change password</h2>

                {error && <p className="auth-error">{error}</p>}
                {success && <p className="auth-success">{success}</p>}

                <form onSubmit={handleSubmit} className="auth-form">
                    <input
                        type="password"
                        placeholder="Current password"
                        value={oldPassword}
                        onChange={handleOldPasswordChange}
                        className="auth-input"
                        required
                    />

                    <input
                        type="password"
                        placeholder="New password"
                        value={newPassword}
                        onChange={handleNewPasswordChange}
                        className="auth-input"
                        required
                    />

                    <input
                        type="password"
                        placeholder="Confirm new password"
                        value={confirmNewPassword}
                        onChange={handleConfirmNewPasswordChange}
                        className="auth-input"
                        required
                    />

                    <button type="submit" className="auth-button">
                        Change password
                    </button>
                </form>
            </div>
        </div>
    );
}
