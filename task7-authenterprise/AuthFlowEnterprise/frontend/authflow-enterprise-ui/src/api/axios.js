import axios from "axios";

const api = axios.create({
  baseURL: "https://localhost:7276/api",
});

api.interceptors.request.use((config) => {

  const token = localStorage.getItem("token");

  const isLoginRequest =
    config.url.includes("/auth/login");

  if (token && !isLoginRequest) {

    config.headers.Authorization =
      `Bearer ${token}`;
  }

  return config;
});

export default api;