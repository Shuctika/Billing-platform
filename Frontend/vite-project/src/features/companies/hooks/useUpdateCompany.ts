import { useMutation, useQueryClient } from "@tanstack/react-query";
import { updateCompany } from "../api/companyApi";
import type{ UpdateCompanyDto } from "../types/companyTypes";

export const useUpdateCompany = () => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      companyId,
      data,
    }: {
      companyId: string;
      data: UpdateCompanyDto;
    }) => updateCompany(companyId, data),

    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["companies"] });
    },
  });
};