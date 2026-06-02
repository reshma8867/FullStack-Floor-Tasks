import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import api from '../api/axios'
import { useAuth } from '../context/AuthContext'

const Login = () => {
  const navigate = useNavigate()
  const { login } = useAuth()

  const [formData, setFormData] = useState({
    email: '',
    password: ''
  })

  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)

  const handleChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    })
  }

  const handleSubmit = async (e) => {
    e.preventDefault()

    try {
      setLoading(true)
      setError('')

      const response = await api.post('/auth/login', formData)

      login(response.data.token)

      navigate('/dashboard')
    } catch (error) {
      setError(error.response?.data?.message || 'Login failed')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="min-h-screen flex items-center justify-center bg-gradient-to-r from-slate-900 to-cyan-700">
      <form
        onSubmit={handleSubmit}
        className="bg-white w-full max-w-md rounded-3xl shadow-2xl p-10"
      >
        <h2 className="text-4xl font-bold text-center mb-8 text-slate-800">
          Login
        </h2>

        <input
          type="email"
          name="email"
          placeholder="Enter email"
          className="w-full border border-slate-300 p-4 rounded-xl mb-5 outline-none focus:border-cyan-500"
          onChange={handleChange}
        />

        <input
          type="password"
          name="password"
          placeholder="Enter password"
          className="w-full border border-slate-300 p-4 rounded-xl mb-5 outline-none focus:border-cyan-500"
          onChange={handleChange}
        />

        {error && (
          <div className="bg-red-100 text-red-600 p-3 rounded-lg mb-4">
            {error}
          </div>
        )}

        <button
          disabled={loading}
          className="w-full bg-slate-900 hover:bg-slate-800 text-white py-4 rounded-xl text-lg font-semibold"
        >
          {loading ? 'Loading...' : 'Login'}
        </button>

        <p className="text-center mt-6">
          Don&apos;t have an account?{' '}
          <Link className="text-cyan-600 font-semibold" to="/register">
            Register
          </Link>
        </p>
      </form>
    </div>
  )
}

export default Login