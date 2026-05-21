import api from "../api/axios";

export const createUser = async (data) => {
  const response = await api.post(
    "/admin/create-user",
    data
  );

  return response.data;
};

export const getUsers = async () => {
  const response = await api.get("/admin/users");

  return response.data;
};