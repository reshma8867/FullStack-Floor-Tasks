import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { loginUser } from "../services/authService";
import "../../public/styles/Login.css";
function Login() {
  const navigate = useNavigate();

  const [formData, setFormData] = useState({
    email: "",
    password: "",
  });

  const [errors, setErrors] = useState({});
  const [backendError, setBackendError] = useState("");
  const [loading, setLoading] = useState(false);

  const validate = () => {
    let tempErrors = {};

    if (!formData.email) {
      tempErrors.email = "Email is required";
    } else if (!/\S+@\S+\.\S+/.test(formData.email)) {
      tempErrors.email = "Invalid email format";
    }

    if (!formData.password) {
      tempErrors.password = "Password is required";
    }

    setErrors(tempErrors);

    return Object.keys(tempErrors).length === 0;
  };

  const handleChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value,
    });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    setBackendError("");

    if (!validate()) return;

    try {
      setLoading(true);

      const response = await loginUser(formData);

      // store user object
      localStorage.setItem(
        "user",
        JSON.stringify(response.data)
      );

      // store JWT token
      localStorage.setItem(
        "token",
        response.data.token
      );

      localStorage.setItem(
        "refreshToken",
        response.data.refreshToken
      );

      if (response.data.role === "Admin") {
        navigate("/admin");
      } 
      else if (response.data.role === "Manager") {
        navigate("/manager");
      } 
      else {
        navigate("/user");
      }

    } catch (error) {
      setBackendError(
        error.response?.data?.message ||
          "Login failed"
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="container">
      <form onSubmit={handleSubmit} className="form">
        <h2>Login</h2>

        <input
          type="email"
          name="email"
          placeholder="Enter email"
          value={formData.email}
          onChange={handleChange}
          className="input"
        />

        {errors.email && (
          <p className="error">{errors.email}</p>
        )}

        <input
          type="password"
          name="password"
          placeholder="Enter password"
          value={formData.password}
          onChange={handleChange}
          className="input"
        />

        {errors.password && (
          <p className="error">{errors.password}</p>
        )}

        {backendError && (
          <p className="error">{backendError}</p>
        )}

        <button
          type="submit"
          disabled={loading}
          className="button"
        >
          {loading ? "Logging in..." : "Login"}
        </button>
      </form>
    </div>
  );
}

export default Login;