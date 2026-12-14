import { useMutation, useQueryClient } from "@tanstack/react-query";
import { createInvoice } from "../api/invoiceApi";
import type { CreateInvoiceDto } from "../types/invoiceTypes";

export const useCreateInvoice = (companyId: string) => {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (data: CreateInvoiceDto) =>
      createInvoice(companyId, data),

    onSuccess: () => {
      queryClient.invalidateQueries({
        queryKey: ["invoices", companyId],
      });

      queryClient.invalidateQueries({
        queryKey: ["customers", companyId],
      });
    },
  });
};