
import { useQuery } from "@tanstack/react-query";
import { getInvoices } from "../api/invoiceApi";

export const useInvoices = (companyId: string) => {
  return useQuery({
    queryKey: ["invoices", companyId],
    queryFn: () => getInvoices(companyId),
    enabled: Boolean(companyId),
  });
};
