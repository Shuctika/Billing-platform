import { useQuery } from "@tanstack/react-query";
import { getCustomers } from "../api/customerApi";

export const useCustomers = (companyId: string) => {
  return useQuery({
    queryKey: ["customers", companyId],
    queryFn: () => getCustomers(companyId),
    enabled: Boolean(companyId),
  });
};