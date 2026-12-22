import { Link } from 'react-router-dom';

function Navbar() {
  return (
    <nav className="navbar">
      <Link to="/">Feed</Link>
      <Link to="/stars">Star Catalog</Link>
      <Link to="/profile">Profile</Link>
    </nav>
  );
}

export default Navbar;