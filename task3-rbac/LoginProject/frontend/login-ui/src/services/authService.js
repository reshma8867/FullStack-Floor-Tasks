import axios from "axios";

const BASE_URL =
  "https://localhost:7058/api/Auth";

export const loginUser = async (data) => {
  return await axios.post(
    `${BASE_URL}/login`,
    data
  );
};

export const refreshToken = async () => {
  const refreshToken =
    localStorage.getItem("refreshToken");

  return await axios.post(
    `${BASE_URL}/refresh-token`,
    refreshToken,
    {
      headers: {
        "Content-Type": "application/json",
      },
    }
  );
};

export const getAuthHeader = () => {
  const token =
    localStorage.getItem("token");

  return {
    headers: {
      Authorization: `Bearer ${token}`,
    },
  };
};

axios.interceptors.response.use(
  (response) => response,

  async (error) => {
    const originalRequest = error.config;

    if (
      error.response?.status === 401 &&
      !originalRequest._retry
    ) {
      originalRequest._retry = true;

      try {
        const response =
          await refreshToken();

        localStorage.setItem(
          "token",
          response.data.token
        );

        originalRequest.headers.Authorization =
          `Bearer ${response.data.token}`;

        return axios(originalRequest);
      } catch (refreshError) {
        localStorage.clear();

        window.location.href = "/";

        return Promise.reject(
          refreshError
        );
      }
    }

    return Promise.reject(error);
  }
);