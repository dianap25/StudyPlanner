import { useNavigate } from 'react-router-dom';

type NavbarProps = {
  isLoggedIn: boolean;
};

export default function WelcomePage({ isLoggedIn }: NavbarProps) {
  const navigate = useNavigate();
  if (isLoggedIn) return null;

  return (
    <div>
      <div className="top-bar">
        <button className="nav-button btn btn-primary" onClick={() => navigate('/login')}>
          Login
        </button>
        <br />
        <button className="nav-button btn btn-primary" onClick={() => navigate('/register')}>
          Register
        </button>
        <button
          type="button"
          className="nav-button btn btn-primary"
          onClick={() => {
            window.location.href = "/api/auth/usos/login";
          }}
        >
          Login with USOS
        </button>

      </div>

      <h1 className="welcome-title">Welcome page</h1>
    </div>
  );
}
