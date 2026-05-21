import { useEffect, useState } from "react";

import axios from "axios";

import { jwtDecode } from "jwt-decode";

import { Link } from "react-router-dom";

import "../assets/styles/UserProfile.css";

function UserProfile() {

    const token =
        localStorage.getItem("token");

    const [user, setUser] =
        useState(null);

    const [file, setFile] =
        useState(null);

    const [message, setMessage] =
        useState("");

    let userId = null;

    if (token) {

        const decoded = jwtDecode(token);

        userId =
            decoded[
            "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
            ];
    }

    const apiBase =
        "https://localhost:7172/api/users";

    const fetchUser = async () => {

        if (!userId) {
            return;
        }

        try {

            const response =
                await axios.get(
                    `${apiBase}/${userId}`,
                    {
                        headers: {
                            Authorization:
                                `Bearer ${token}`
                        }
                    }
                );

            setUser(response.data);

        } catch (error) {

            console.error(error);
        }
    };

    useEffect(() => {

        fetchUser();

    }, []);

    const handleFileChange = (e) => {

        setFile(e.target.files[0]);
    };

    const uploadImage = async () => {

        if (!token) {

            setMessage(
                "Please login to upload profile picture"
            );

            return;
        }

        if (!file) {

            setMessage(
                "Please select a file"
            );

            return;
        }

        try {

            const formData =
                new FormData();

            formData.append(
                "file",
                file
            );

            const response =
                await axios.post(
                    `${apiBase}/${userId}/upload`,
                    formData,
                    {
                        headers: {
                            Authorization:
                                `Bearer ${token}`,
                            "Content-Type":
                                "multipart/form-data"
                        }
                    }
                );

            setMessage(
                response.data.message
            );

            fetchUser();

        } catch (error) {

            console.error(error);

            setMessage(
                error.response?.data ||
                "Upload failed"
            );
        }
    };

    return (

        <div className="page">

            <div className="profile-card">

                <h1>User Profile</h1>

                <img
                    src={
                        user?.profilePictureUrl ||
                        "https://via.placeholder.com/150"
                    }
                    alt="Profile"
                    className="profile-image"
                />

                {user ? (
                    <>
                        <h2>{user.name}</h2>

                        <p>{user.email}</p>
                    </>
                ) : (
                    <p>
                        Please login to view profile
                    </p>
                )}

                {token ? (
                    <>
                        <input
                            type="file"
                            onChange={handleFileChange}
                        />

                        <button
                            onClick={uploadImage}
                        >
                            Change Profile Picture
                        </button>
                    </>
                ) : (
                    <div>

                        <p>
                            Please login to
                            change profile picture
                        </p>

                        <Link to="/">
                            Go To Login
                        </Link>

                    </div>
                )}

                <p className="message">
                    {message}
                </p>

            </div>

        </div>
    );
}

export default UserProfile;