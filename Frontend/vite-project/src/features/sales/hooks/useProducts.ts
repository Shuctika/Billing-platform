import { useQuery } from "@tanstack/react-query";
import { getProducts } from "../api/productApi";

export const useProducts = (companyId: string) => {
  return useQuery({
    queryKey: ["products", companyId],
    queryFn: () => getProducts(companyId),
    enabled: Boolean(companyId),
  });
};