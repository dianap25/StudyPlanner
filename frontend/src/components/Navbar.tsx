import { Link } from 'react-router-dom';

type NavbarProps = {
  isLoggedIn: boolean;
  onLogout: () => void;
};

export default function Navbar({ isLoggedIn, onLogout }: NavbarProps) {
  if (!isLoggedIn) return null;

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
          <li className="nav-item">
            <Link className="nav-link px-3" to="/settings">
              My Profile
            </Link>
          </li>
          <li className="nav-item">
            <Link className="nav-link px-3" to="/schedules">
              My Schedules
            </Link>
          </li>
        </ul>

        <button className="btn btn-outline-secondary ms-auto" onClick={onLogout}>
          Logout
        </button>
      </div>
    </nav>
  );
}
