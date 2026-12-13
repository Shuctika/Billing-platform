import { useQuery } from "@tanstack/react-query";
import { getCompanies } from "../api/companyApi";

export const useCompanies = () => {
  return useQuery({
    queryKey: ["companies"],
    queryFn: getCompanies,
  });
};