import type { IAddRole, ILogin } from "../types/user";
import apiClient from "./apiClient";
import { ENDPOINTS } from "./endpoints";

export const getAllUsers = async () => {
  const response = await apiClient.get(ENDPOINTS.USER.GET_ALL_USERS);
  return response.data;
}

export const getAllRoles = async () => {
  const response = await apiClient.get(ENDPOINTS.USER.GET_ALL_ROLES);
  return response.data;
}

export const AddRole = async (payload: IAddRole) => {
  const response = await apiClient.post(ENDPOINTS.USER.ADD_ROLE, payload);
  return response.data;
}

export const Login = async (payload: ILogin) => {
  const response = await apiClient.post(ENDPOINTS.USER.LOGIN, payload);
  return response.data;
}