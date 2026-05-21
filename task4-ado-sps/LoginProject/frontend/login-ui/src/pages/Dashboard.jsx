import { useEffect } from "react";
import { useNavigate } from "react-router-dom";
import "../../public/styles/Dashboard.css";

function Dashboard() {
  const navigate = useNavigate();

  const user = JSON.parse(
    localStorage.getItem("user")
  );

  const token =
    localStorage.getItem("token");

  useEffect(() => {
    if (!token) {
      navigate("/");
    }
  }, []);

  const handleLogout = () => {
    localStorage.clear();

    navigate("/");
  };

  return (
    <div className="dashboard-container">
      <div className="dashboard-card">

        <h1 className="dashboard-title">
          Dashboard
        </h1>

        <p className="success-text">
          Login Successful
        </p>

        <h2 className="welcome-text">
          Welcome{" "}
          <span className="user-name">
            {user?.name}
          </span>
        </h2>

        <div className="role-box">
          <span className="role-label">
            User ID:
          </span>{" "}
          {user?.id}
        </div>

        <div className="role-box">
          <span className="role-label">
            Role:
          </span>{" "}
          {user?.role}
        </div>

        {/* {
          user?.role === "Admin" && (
            <div className="role-section">
              <h3>Admin Panel</h3>

              <p>
                You can manage users
              </p>
            </div>
          )
        }

        {
          user?.role === "Manager" && (
            <div className="role-section">
              <h3>Manager Panel</h3>

              <p>
                You can manage reports
              </p>
            </div>
          )
        }

        {
          user?.role === "User" && (
            <div className="role-section">
              <h3>User Panel</h3>

              <p>
                Welcome normal user
              </p>
            </div>
          )
        } */}

        <div className="token-box">
          <h3>JWT Token</h3>

          <textarea
            value={token || ""}
            readOnly
            rows={8}
            className="token-area"
          />
        </div>

        <button
          onClick={handleLogout}
          className="logout-btn"
        >
          Logout
        </button>

      </div>
    </div>
  );
}

export default Dashboard;