import axiosInstance from "../../../api/axiosInstance";
import type { Customer, CreateCustomerDto } from "../types/customerTypes";

export const getCustomers = async (
  companyId: string
): Promise<Customer[]> => {
  const response = await axiosInstance.get<Customer[]>(
    `/companies/${companyId}/customers`
  );

  return response.data;
};

export const createCustomer = async (
  companyId: string,
  data: CreateCustomerDto
): Promise<Customer> => {
  const response = await axiosInstance.post<Customer>(
    `/companies/${companyId}/customers`,
    data
  );

  return response.data;
};