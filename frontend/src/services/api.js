import axios from "axios";

const API = axios.create({
  baseURL: "http://localhost:5256/api"
});

// ITEM APIs
export const getItems = () => API.get("/Item");
export const createItem = (data) => API.post("/Item", data);
export const updateItem = (data) => API.put("/Item", data);
export const deleteItem = (code) => API.delete(`/Item/${code}`);

export default API;