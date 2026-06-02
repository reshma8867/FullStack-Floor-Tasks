import api from "../api/axios";

export const getDepartmentUsers = async (departmentId) => {
  const response = await api.get(
    `/departments/${departmentId}/users`
  );

  return response.data;
};

export const transferDepartment = async (data) => {
  const response = await api.put(
    "/departments/transfer",
    data
  );

  return response.data;
};