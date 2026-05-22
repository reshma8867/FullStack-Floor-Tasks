import { ShieldCheck, Lock, Users, KeyRound } from "lucide-react";

function HomePage() {
  return (
    <div className="min-h-screen bg-gradient-to-br from-blue-100 via-white to-indigo-100">
      
      <nav className="bg-white shadow-md px-10 py-5 flex justify-between items-center">
        <h1 className="text-2xl font-bold text-blue-700">
          AuthFlow Enterprise
        </h1>

        <button
          onClick={() => {
            localStorage.clear();
            window.location.href = "/login";
          }}
          className="bg-red-500 hover:bg-red-600 text-white px-5 py-2 rounded-lg transition"
        >
          Logout
        </button>
      </nav>

      <div className="max-w-7xl mx-auto px-6 py-16">
        <div className="grid md:grid-cols-2 gap-10 items-center">
          
          <div>
            <h1 className="text-5xl font-extrabold text-gray-800 leading-tight mb-6">
              Secure Authentication <br />
              Management System
            </h1>

            <p className="text-lg text-gray-600 mb-8 leading-8">
              Welcome to AuthFlow Enterprise. This platform provides
              secure authentication, role-based authorization,
              refresh token handling, mandatory password change,
              email notifications, and enterprise-level security.
            </p>

            <div className="flex gap-4">
              <button className="bg-blue-600 hover:bg-blue-700 text-white px-6 py-3 rounded-xl shadow-lg transition">
                Explore Features
              </button>

              <button className="border border-blue-600 text-blue-600 hover:bg-blue-50 px-6 py-3 rounded-xl transition">
                Learn More
              </button>
            </div>
          </div>

          <div className="bg-white rounded-3xl shadow-2xl p-10">
            <h2 className="text-3xl font-bold text-blue-700 mb-8 text-center">
              Dashboard Overview
            </h2>

            <div className="space-y-6">

              <div className="flex items-center gap-5 p-5 bg-blue-50 rounded-2xl">
                <ShieldCheck className="text-blue-600" size={40} />
                <div>
                  <h3 className="font-bold text-lg">
                    JWT Authentication
                  </h3>
                  <p className="text-gray-600 text-sm">
                    Secure login with access tokens.
                  </p>
                </div>
              </div>

              <div className="flex items-center gap-5 p-5 bg-indigo-50 rounded-2xl">
                <Lock className="text-indigo-600" size={40} />
                <div>
                  <h3 className="font-bold text-lg">
                    Refresh Tokens
                  </h3>
                  <p className="text-gray-600 text-sm">
                    Token renewal for better security.
                  </p>
                </div>
              </div>

              <div className="flex items-center gap-5 p-5 bg-cyan-50 rounded-2xl">
                <Users className="text-cyan-600" size={40} />
                <div>
                  <h3 className="font-bold text-lg">
                    Role Management
                  </h3>
                  <p className="text-gray-600 text-sm">
                    Admin and User access control.
                  </p>
                </div>
              </div>

              <div className="flex items-center gap-5 p-5 bg-purple-50 rounded-2xl">
                <KeyRound className="text-purple-600" size={40} />
                <div>
                  <h3 className="font-bold text-lg">
                    Password Security
                  </h3>
                  <p className="text-gray-600 text-sm">
                    Mandatory password change protection.
                  </p>
                </div>
              </div>

            </div>
          </div>
        </div>

        <div className="mt-20 grid md:grid-cols-3 gap-8">
          
          <div className="bg-white rounded-2xl shadow-xl p-8">
            <h3 className="text-2xl font-bold text-blue-700 mb-4">
              Enterprise Ready
            </h3>

            <p className="text-gray-600 leading-7">
              Built using Clean Architecture with scalable backend
              services and modern frontend technologies.
            </p>
          </div>

          <div className="bg-white rounded-2xl shadow-xl p-8">
            <h3 className="text-2xl font-bold text-blue-700 mb-4">
              Secure APIs
            </h3>

            <p className="text-gray-600 leading-7">
              Protected APIs using JWT authorization,
              refresh tokens, and middleware exception handling.
            </p>
          </div>

          <div className="bg-white rounded-2xl shadow-xl p-8">
            <h3 className="text-2xl font-bold text-blue-700 mb-4">
              Modern UI
            </h3>

            <p className="text-gray-600 leading-7">
              Responsive React + Tailwind CSS interface
              with professional enterprise-level design.
            </p>
          </div>

        </div>
      </div>
    </div>
  );
}

export default HomePage;
