import { Link } from 'react-router-dom';

export default function Navbar() {
  return (
    <nav className="navbar bg-body-tertiary">
      <div className="container-fluid">
        <span className="navbar-brand mb-0 h1">IPS</span>
        <ul className="navbar-nav flex-row me-auto ms-3">
          <li className="nav-item">
            <Link className="nav-link px-3" to="/">
              Home
            </Link>
          </li>
          <li className="nav-item">
            <span className="nav-link px-3">My Profile</span>
          </li>
          <li className="nav-item">
            <Link className="nav-link px-3" to="/schedules">
              My Schedules
            </Link>
          </li>
        </ul>
      </div>
    </nav>
  );
}
