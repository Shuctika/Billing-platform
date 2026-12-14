import { useMutation, useQueryClient } from "@tanstack/react-query";
import { createCustomer } from "../api/customerApi";
import type { CreateCustomerDto } from "../types/customerTypes";

export const useCreateCustomer = (companyId: string) => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (data: CreateCustomerDto) =>
      createCustomer(companyId, data),

    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["customers", companyId],
      });
    },
  });
};