import { useNavigate } from "react-router-dom";
import { useEffect } from "react";
import "././styles/Admin.css";

function Admin() {
  const navigate = useNavigate();

  const user = JSON.parse(
    localStorage.getItem("user")
  );
  const token = localStorage.getItem("token");
  const refreshToken = localStorage.getItem("refreshToken");

  useEffect(() => {
    if (!user || user.role !== "Admin") {
      navigate("/");
    }
  }, []);

  const handleLogout = () => {
    localStorage.clear();
    navigate("/");
  };

  return (
    <div className="admin-container">
      <div className="admin-card">

        <h1 className="admin-title">
          Admin Dashboard
        </h1>

        <p className="admin-welcome">
          Welcome{" "}
          <span className="admin-name">
            {user?.name}
          </span>
        </p>

        <div className="admin-box">
          <span className="admin-label">
            Role:
          </span>{" "}
          {user?.role}
        </div>

        <div className="admin-box">
          <span className="admin-label">
            Email:
          </span>{" "}
          {user?.email}
        </div>

        <div className="admin-badge">
           You have full system access
        </div>

        <div className="token-box">

          <h3>JWT Token</h3>

          <textarea
            value={token || ""}
            readOnly
            rows={8}
            className="token-area"
          />

        </div>

        <div className="token-box">

          <h3>Refresh Token</h3>

          <textarea
            value={refreshToken || ""}
            readOnly
            rows={5}
            className="token-area"
          />

        </div>

        <div className="user-box">
          <span className="user-label">
            GUID:
          </span>{" "}
          {user?.userGuid}
        </div>

        <button
          onClick={handleLogout}
          className="admin-btn"
        >
          Logout
        </button>

      </div>
    </div>
  );
}

export default Admin; 