import axios from "axios";

const api = axios.create({
  baseURL: "/api",
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem("token");
  if (token) {
    config.headers = config.headers ?? {};
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

export async function apiPost<TResponse, TBody = unknown>(
  url: string,
  data: TBody
): Promise<TResponse> {
  const res = await api.post<TResponse>(url, data);
  return res.data;
}

export default api;
