import { useState } from "react";

import {
    registerUser
} from "../services/authService";

import {
    Link,
    useNavigate
} from "react-router-dom";

import "../assets/styles/Register.css";

function Register() {

    const navigate = useNavigate();

    const [name, setName] =
        useState("");

    const [email, setEmail] =
        useState("");

    const [password, setPassword] =
        useState("");

    const [message, setMessage] =
        useState("");

    const register = async () => {

        if (!name.trim()) {
            setMessage("Name is required");
            return;
        }

        if (!email.trim()) {
            setMessage("Email is required");
            return;
        }

        if (!password.trim()) {
            setMessage("Password is required");
            return;
        }

        if (password.length < 6) {
            setMessage(
                "Password must be at least 6 characters"
            );
            return;
        }

        try {

            await registerUser(
                name,
                email,
                password
            );

            setMessage(
                "Registration successful"
            );

            navigate("/");

        } catch (error) {

            setMessage(
                error.response?.data ||
                "Registration failed"
            );
        }
    };

    return (

        <div className="register-page">

            <div className="register-card">

                <h2>Create Account</h2>

                <input
                    type="text"
                    placeholder="Name"
                    value={name}
                    onChange={(e) =>
                        setName(e.target.value)}
                />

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

                <button onClick={register}>
                    Register
                </button>

                <p className="message">
                    {message}
                </p>

                <p className="switch-link">

                    Already have an account?

                    <Link to="/">
                        Login
                    </Link>

                </p>

            </div>

        </div>
    );
}

export default Register;