import axiosInstance from "../../../api/axiosInstance";
import type { Product } from "../types/productTypes";

export const getProducts = async (
  companyId: string
): Promise<Product[]> => {
  const response = await axiosInstance.get<Product[]>(
    `/companies/${companyId}/products`
  );

  return response.data;
};