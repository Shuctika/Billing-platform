
import axiosInstance from "../../../api/axiosInstance";
import type {
  Invoice,
  CreateInvoiceDto,
} from "../types/invoiceTypes";

export const getInvoices = async (
  companyId: string
): Promise<Invoice[]> => {
  const response = await axiosInstance.get<Invoice[]>(
    `/companies/${companyId}/invoices`
  );

  return response.data;
};

export const getInvoiceById = async (
  companyId: string,
  invoiceId: string
): Promise<Invoice> => {
  const response = await axiosInstance.get<Invoice>(
    `/companies/${companyId}/invoices/${invoiceId}`
  );

  return response.data;
};

export const getNextInvoiceNumber = async (
  companyId: string
): Promise<string> => {
  const response = await axiosInstance.get<{ invoiceNumber: string }>(
    `/companies/${companyId}/invoices/next-number`
  );

  return response.data.invoiceNumber;
};

export const createInvoice = async (
  companyId: string,
  data: CreateInvoiceDto
): Promise<Invoice> => {
  const response = await axiosInstance.post<Invoice>(
    `/companies/${companyId}/invoices`,
    data
  );

  return response.data;
};
