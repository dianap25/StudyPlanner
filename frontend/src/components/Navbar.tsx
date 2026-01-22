import { Link } from "react-router-dom";
import { hasRole } from "../utils/jwt";

type NavbarProps = {
  isLoggedIn: boolean;
  onLogout: () => void;
};

export default function Navbar({ isLoggedIn, onLogout }: NavbarProps) {
  if (!isLoggedIn) return null;

  const token = localStorage.getItem("token");
  const isUser = token ? hasRole(token, "User") : false;
  const isAdmin = token ? hasRole(token, "Admin") : false;

  return (
    <nav className="navbar navbar-expand-lg navbar-dark bg-primary">
      <div className="container-fluid">
        <span className="navbar-brand mb-0 h1">IPS</span>

        <ul className="navbar-nav flex-row me-auto ms-3">
          <li className="nav-item">
            <Link className="nav-link px-3" to="/">
              Home
            </Link>
          </li>

          {isUser && (
            <li className="nav-item">
              <Link className="nav-link px-3" to="/settings">
                My Profile
              </Link>
            </li>
          )}

          <li className="nav-item">
            <Link className="nav-link px-3" to="/schedules">
              My Schedules
            </Link>
          </li>

          {isAdmin && (
            <li className="nav-item">
              <Link className="nav-link px-3" to="/adminpanel">
                Admin panel
              </Link>
            </li>
          )}
        </ul>

        <button className="btn btn-outline-secondary ms-auto" onClick={onLogout}>
          Logout
        </button>
      </div>
    </nav>
  );
}
