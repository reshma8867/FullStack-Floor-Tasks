import { useAuth } from '../context/AuthContext'

const Home = () => {
  const { user } = useAuth()

  return (
    <div className="max-w-7xl mx-auto p-10">
      <div className="bg-white rounded-3xl shadow-xl p-10">
        <h1 className="text-5xl font-bold text-slate-800 mb-6">
          Welcome Back
        </h1>

        <div className="grid md:grid-cols-2 gap-6">
          <div className="bg-slate-100 p-6 rounded-2xl">
            <h2 className="text-xl font-bold mb-4">User Information</h2>

            <p className="mb-3">
              <span className="font-semibold">Email:</span> {user?.email}
            </p>

            <p className="mb-3">
              <span className="font-semibold">Role:</span> {user?.role}
            </p>

            <p>
              <span className="font-semibold">User ID:</span> {user?.userId}
            </p>
          </div>

          <div className="bg-cyan-500 text-white p-6 rounded-2xl">
            <h2 className="text-2xl font-bold mb-4">
              Security Features
            </h2>

            <ul className="space-y-3">
              <li>JWT Authentication</li>
              <li>Password Change</li>
              <li>Password History Validation</li>
              <li>Account Lock System</li>
              <li>Unlock Account</li>
            </ul>
          </div>
        </div>
      </div>
    </div>
  )
}

export default Home