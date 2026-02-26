import axios from "axios";

const API_URL = "http://localhost:5036/api/invoices";

export const determineApprovers = async (payload) => {
  const response = await axios.post(
    `${API_URL}/determine-approvers`,
    payload
  );
  return response.data.approvers;
};

export default {
  determineApprovers,
};