import { useNavigate } from "react-router-dom";
import { useEffect } from "react";
import "././styles/User.css";

function User() {
  const navigate = useNavigate();

  const user = JSON.parse(
    localStorage.getItem("user")
  );
  const token = localStorage.getItem("token");
  const refreshToken = localStorage.getItem("refreshToken");

  useEffect(() => {
    if (!user || user.role !== "User") {
      navigate("/");
    }
  }, []);

  const handleLogout = () => {
    localStorage.clear();
    navigate("/");
  };

  return (
    <div className="user-container">
      <div className="user-card">

        <h1 className="user-title">
          User Dashboard
        </h1>

        <p className="user-welcome">
          Welcome{" "}
          <span className="user-name">
            {user?.name}
          </span>
        </p>

        <div className="user-box">
          <span className="user-label">
            Role:
          </span>{" "}
          {user?.role}
        </div>

        <div className="user-box">
          <span className="user-label">
            Email:
          </span>{" "}
          {user?.email}
        </div>

        <div className="user-badge">
           Normal user access dashboard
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
          className="user-btn"
        >
          Logout
        </button>

      </div>
    </div>
  );
}

export default User;