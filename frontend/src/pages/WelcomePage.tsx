import { useNavigate } from "react-router-dom";

type NavbarProps = {
    isLoggedIn: boolean;
};

export default function WelcomePage({ isLoggedIn }: NavbarProps) {
    const navigate = useNavigate();
    if (isLoggedIn) return null;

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
