import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext'; 

function Navbar() {
  const { user, logout } = useAuth();

  return (
    <nav className="navbar">
      <Link to="/">Feed</Link>
      <Link to="/stars">Star Catalog</Link>
      {user ? (
        <>
          <Link to="/profile">Profile ({user.name})</Link>
          <button onClick={logout} className="logout-btn">Log Out</button>
        </>
      ) : (
        <Link to="/login">Login</Link>
      )}
    </nav>
  );
}

export default Navbar;
