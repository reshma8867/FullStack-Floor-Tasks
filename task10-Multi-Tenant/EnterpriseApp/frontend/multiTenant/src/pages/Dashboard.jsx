import { useContext, useEffect, useState } from "react";
import { AuthContext } from "../context/AuthContext";
import { getDepartmentUsers } from "../services/departmentService";

const Dashboard = () => {
  const { auth } = useContext(AuthContext);

  const [users, setUsers] = useState([]);

  useEffect(() => {
    loadUsers();
  }, []);

  const loadUsers = async () => {
    try {
      const departmentId =
        auth.user.DepartmentId;

      const data =
        await getDepartmentUsers(
          departmentId
        );

      setUsers(data);
    } catch (err) {
      console.log(err);
    }
  };

  return (
    <div className="p-6">
      <h1 className="text-3xl font-bold mb-6">
        Dashboard
      </h1>

      <table className="w-full border">
        <thead>
          <tr className="bg-gray-200">
            <th>Name</th>
            <th>Email</th>
            <th>Role</th>
          </tr>
        </thead>

        <tbody>
          {users.map((user) => (
            <tr
              key={user.id}
              className="text-center border-t"
            >
              <td>{user.name}</td>
              <td>{user.email}</td>
              <td>{user.role}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};

export default Dashboard;