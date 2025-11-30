import { useNavigate } from "react-router-dom";

export default function WelcomePage() {
    const navigate = useNavigate();

    return (
        <div>

            <div className="top-bar">
                <button className="nav-button" onClick={() => navigate("/login")}>
                    Login
                </button>
                <br/>
                <button className="nav-button" onClick={() => navigate("/register")}>
                    Register
                </button>
            </div>

            <h1 className="welcome-title">Welcome page</h1>

        </div>
    );
}
