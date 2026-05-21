import { useNavigate } from "react-router-dom";
import { useEffect } from "react";
import "././styles/Manager.css";

function Manager() {
  const navigate = useNavigate();

  const user = JSON.parse(
    localStorage.getItem("user")
  );
  const token = localStorage.getItem("token");
  const refreshToken = localStorage.getItem("refreshToken");

  useEffect(() => {
    if (!user || user.role !== "Manager") {
      navigate("/");
    }
  }, []);

  const handleLogout = () => {
    localStorage.clear();
    navigate("/");
  };

  return (
    <div className="manager-container">
      <div className="manager-card">

        <h1 className="manager-title">
          Manager Dashboard
        </h1>

        <p className="manager-welcome">
          Welcome{" "}
          <span className="manager-name">
            {user?.name}
          </span>
        </p>

        <div className="manager-box">
          <span className="manager-label">
            Role:
          </span>{" "}
          {user?.role}
        </div>

        <div className="manager-box">
          <span className="manager-label">
            Email:
          </span>{" "}
          {user?.email}
        </div>

        <div className="manager-badge">
           You can manage reports & analytics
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
          className="manager-btn"
        >
          Logout
        </button>

      </div>
    </div>
  );
}

export default Manager;