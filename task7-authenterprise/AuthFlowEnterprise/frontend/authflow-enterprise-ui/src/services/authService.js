import api from "../api/axios";

export const loginUser = async (data) => {
  const response = await api.post("/auth/login", data);

  return response.data;
};

export const changePassword = async (data) => {
  const response = await api.post(
    "/auth/change-password",
    data
  );

  return response.data;
};