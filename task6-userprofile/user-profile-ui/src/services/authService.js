import axios from "axios";

const API =
    "https://localhost:7172/api";

export const loginUser = async (
    email,
    password
) => {

    return await axios.post(
        `${API}/auth/login`,
        {
            email,
            password
        }
    );
};

export const registerUser = async (
    name,
    email,
    password
) => {

    return await axios.post(
        `${API}/auth/register`,
        {
            name,
            email,
            password
        }
    );
};