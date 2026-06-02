import { useAuth } from '../context/AuthContext'

const Dashboard = () => {
  const { user } = useAuth()

  return (
    <div className="min-h-screen flex items-center justify-center p-6">
      <div className="bg-white shadow-2xl rounded-3xl p-10 w-full max-w-2xl">
        <h1 className="text-4xl font-bold text-slate-800 mb-8">
          Welcome to SecureAuth
        </h1>

        <div className="space-y-4">
          <div className="bg-slate-100 p-4 rounded-xl">
            <p className="text-sm text-slate-500">Role</p>
            <p className="text-xl font-semibold text-slate-800">
              {user?.role}
            </p>
          </div>

          <div className="bg-slate-100 p-4 rounded-xl">
            <p className="text-sm text-slate-500">User ID</p>
            <p className="text-lg font-medium text-slate-800 break-all">
              {user?.userId}
            </p>
          </div>
        </div>
      </div>
    </div>
  )
}

export default Dashboard