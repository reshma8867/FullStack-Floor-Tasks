import axios from "axios";

const API_URL =
  "https://localhost:7058/api/Auth/login";

export const loginUser = async (data) => {
  return await axios.post(API_URL, data);
};

export const getAuthHeader = () => {
  const token = localStorage.getItem("token");

  return {
    headers: {
      Authorization: `Bearer ${token}`,
    },
  };
};