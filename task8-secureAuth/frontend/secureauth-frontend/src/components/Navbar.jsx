import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'

const Navbar = () => {
  const { user, logout } = useAuth()
  const navigate = useNavigate()

  const handleLogout = () => {
    logout()
    navigate('/login')
  }

  return (
    <div className="bg-slate-900 text-white shadow-lg">
      <div className="max-w-7xl mx-auto px-6 py-4 flex items-center justify-between">
        <h1 className="text-3xl font-bold">SecureAuth</h1>

        {user && (
          <div className="flex items-center gap-6">
            <Link className="hover:text-cyan-400" to="/">
              Home
            </Link>

            <Link className="hover:text-cyan-400" to="/change-password">
              Change Password
            </Link>

            {user?.role === 'Admin' && (
              <Link className="hover:text-cyan-400" to="/unlock">
                Unlock Account
              </Link>
            )}

            <button
              onClick={handleLogout}
              className="bg-red-500 hover:bg-red-600 px-5 py-2 rounded-lg"
            >
              Logout
            </button>
          </div>
        )}
      </div>
    </div>
  )
}

export default Navbar