import { useState } from "react";
import axios from "axios";
import {
    Link,
    useNavigate
} from "react-router-dom";

import "../assets/styles/Login.css";

function Login() {

    const navigate = useNavigate();

    const [email, setEmail] =
        useState("");

    const [password, setPassword] =
        useState("");

    const [message, setMessage] =
        useState("");

    const login = async () => {

        if (!email.trim()) {
            setMessage("Email is required");
            return;
        }

        if (!password.trim()) {
            setMessage("Password is required");
            return;
        }

        try {

            const response = await axios.post(
                "https://localhost:7172/api/auth/login",
                {
                    email,
                    password
                }
            );

            localStorage.setItem(
                "token",
                response.data.token
            );

            navigate("/profile");

        } catch (error) {

            console.error(error);

            setMessage(
                error.response?.data ||
                "Invalid credentials"
            );
        }
    };

    return (

        <div className="login-page">

            <div className="login-card">

                <h2>Login</h2>

                <input
                    type="email"
                    placeholder="Email"
                    value={email}
                    onChange={(e) =>
                        setEmail(e.target.value)}
                />

                <input
                    type="password"
                    placeholder="Password"
                    value={password}
                    onChange={(e) =>
                        setPassword(e.target.value)}
                />

                <button onClick={login}>
                    Login
                </button>

                <p className="message">
                    {message}
                </p>

                <p className="switch-link">

                    Don't have an account?

                    <Link to="/register">
                        Register
                    </Link>

                </p>

            </div>

        </div>
    );
}

export default Login;