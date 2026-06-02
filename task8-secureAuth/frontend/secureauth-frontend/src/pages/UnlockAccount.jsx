import { useState } from 'react'
import api from '../api/axios'

const UnlockAccount = () => {
  const [guid, setGuid] = useState('')
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')

  const handleSubmit = async (e) => {
    e.preventDefault()

    setMessage('')
    setError('')

    try {
      const response = await api.post(`/auth/unlock/${guid}`)

      setMessage(response.data.message)
      setGuid('')
    } catch (err) {
      setError(
        err.response?.data?.message ||
          'Failed to unlock account'
      )
    }
  }

  return (
    <div className="min-h-screen flex items-center justify-center p-6">
      <form
        onSubmit={handleSubmit}
        className="bg-white shadow-2xl rounded-3xl p-10 w-full max-w-md"
      >
        <h2 className="text-3xl font-bold text-center mb-8 text-slate-800">
          Unlock Account
        </h2>

        <input
          type="text"
          placeholder="Enter User GUID"
          value={guid}
          onChange={(e) => setGuid(e.target.value)}
          className="w-full border border-slate-300 rounded-xl p-3 mb-4 outline-none focus:border-slate-600"
        />

        <button className="w-full bg-slate-900 hover:bg-slate-800 text-white py-3 rounded-xl transition">
          Unlock Account
        </button>

        {message && (
          <div className="bg-green-100 text-green-700 p-3 rounded-xl mt-4 text-center">
            {message}
          </div>
        )}

        {error && (
          <div className="bg-red-100 text-red-700 p-3 rounded-xl mt-4 text-center">
            {error}
          </div>
        )}
      </form>
    </div>
  )
}

export default UnlockAccount