import {
  BrowserRouter,
  Routes,
  Route,
  Navigate
} from 'react-router-dom'

import Navbar from './components/Navbar'
import ProtectedRoute from './components/ProtectedRoute'

import Login from './pages/Login'
import Register from './pages/Register'
import Dashboard from './pages/Dashboard'
import ChangePassword from './pages/ChangePassword'
import UnlockAccount from './pages/UnlockAccount'

import { useAuth } from './context/AuthContext'

const AppRoutes = () => {
  const { user } = useAuth()

  return (
    <Routes>
      {/* PUBLIC ROUTES */}

      <Route
        path="/login"
        element={
          user ? <Navigate to="/dashboard" /> : <Login />
        }
      />

      <Route
        path="/register"
        element={
          user ? <Navigate to="/dashboard" /> : <Register />
        }
      />

      {/* PROTECTED ROUTES */}

      <Route
        path="/dashboard"
        element={
          <ProtectedRoute>
            <Dashboard />
          </ProtectedRoute>
        }
      />

      <Route
        path="/change-password"
        element={
          <ProtectedRoute>
            <ChangePassword />
          </ProtectedRoute>
        }
      />

      {/* ADMIN ONLY */}

      <Route
        path="/unlock"
        element={
          <ProtectedRoute adminOnly={true}>
            <UnlockAccount />
          </ProtectedRoute>
        }
      />

      {/* DEFAULT ROUTE */}

      <Route
        path="/"
        element={
          user
            ? <Navigate to="/dashboard" />
            : <Navigate to="/login" />
        }
      />
    </Routes>
  )
}

const App = () => {
  return (
    <BrowserRouter>
      <div className="min-h-screen bg-slate-100">
        <Navbar />
        <AppRoutes />
      </div>
    </BrowserRouter>
  )
}

export default App