import CreateUserPage from "./CreateUserPage";

function AdminDashboard() {
  return (
    <div className="min-h-screen bg-gray-100">
      <div className="bg-blue-700 text-white p-5 shadow-lg">
        <h1 className="text-2xl font-bold">
          Admin Dashboard
        </h1>
      </div>

      <div className="p-8">
        <CreateUserPage />
      </div>
    </div>
  );
}

export default AdminDashboard;