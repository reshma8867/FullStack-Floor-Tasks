import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import api from '../api/axios'

const Register = () => {
  const navigate = useNavigate()

  const [formData, setFormData] = useState({
    fullName: '',
    email: '',
    password: ''
  })

  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  const handleChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    })
  }

  const handleSubmit = async (e) => {
    e.preventDefault()

    try {
      setError('')
      setSuccess('')

      const response = await api.post('/auth/register', formData)

      setSuccess(response.data.message)

      setTimeout(() => {
        navigate('/login')
      }, 1500)
    } catch (error) {
      setError(error.response?.data?.message || 'Registration failed')
    }
  }

  return (
    <div className="min-h-screen flex items-center justify-center bg-gradient-to-r from-cyan-700 to-slate-900">
      <form
        onSubmit={handleSubmit}
        className="bg-white w-full max-w-md rounded-3xl shadow-2xl p-10"
      >
        <h2 className="text-4xl font-bold text-center mb-8 text-slate-800">
          Register
        </h2>

        <input
          type="text"
          name="fullName"
          placeholder="Full name"
          className="w-full border border-slate-300 p-4 rounded-xl mb-5"
          onChange={handleChange}
        />

        <input
          type="email"
          name="email"
          placeholder="Enter email"
          className="w-full border border-slate-300 p-4 rounded-xl mb-5"
          onChange={handleChange}
        />

        <input
          type="password"
          name="password"
          placeholder="Enter password"
          className="w-full border border-slate-300 p-4 rounded-xl mb-5"
          onChange={handleChange}
        />

        <p className="text-sm text-slate-500 mb-4">
          Password must contain:
          <br />
          • Minimum 8 characters
          <br />
          • One uppercase letter
          <br />
          • One number
          <br />
          • One special character
        </p>

        {error && (
          <div className="bg-red-100 text-red-600 p-3 rounded-lg mb-4">
            {error}
          </div>
        )}

        {success && (
          <div className="bg-green-100 text-green-700 p-3 rounded-lg mb-4">
            {success}
          </div>
        )}

        <button className="w-full bg-slate-900 hover:bg-slate-800 text-white py-4 rounded-xl text-lg font-semibold">
          Register
        </button>

        <p className="text-center mt-6">
          Already have an account?{' '}
          <Link className="text-cyan-600 font-semibold" to="/login">
            Login
          </Link>
        </p>
      </form>
    </div>  
  )
}

export default Register