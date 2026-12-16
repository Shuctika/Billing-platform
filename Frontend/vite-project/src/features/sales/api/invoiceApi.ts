
import axiosInstance from "../../../api/axiosInstance";

import type {
  Invoice,
  CreateInvoiceDto,
  InvoiceResponse,
  UpdateInvoiceDto,
  AddInvoiceItemDto,
  UpdateInvoiceItemDto,
} from "../types/invoiceTypes";

// GET ALL INVOICES
export const getInvoices = async (
  companyId: string
): Promise<Invoice[]> => {
  const response = await axiosInstance.get<Invoice[]>(
    `/companies/${companyId}/invoices`
  );

  return response.data;
};

// GET INVOICE BY ID
export const getInvoiceById = async (
  companyId: string,
  invoiceId: string
): Promise<Invoice> => {
  const response = await axiosInstance.get<Invoice>(
    `/companies/${companyId}/invoices/${invoiceId}`
  );

  return response.data;
};

// GET NEXT INVOICE NUMBER
export const getNextInvoiceNumber = async (
  companyId: string
): Promise<string> => {
  const response = await axiosInstance.get<{ invoiceNumber: string }>(
    `/companies/${companyId}/invoices/next-number`
  );

  return response.data.invoiceNumber;
};

// CREATE INVOICE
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

// UPDATE INVOICE DETAILS
export const updateInvoice = async (
  companyId: string,
  invoiceId: string,
  data: UpdateInvoiceDto
): Promise<Invoice> => {
  const response = await axiosInstance.put<Invoice>(
    `/companies/${companyId}/invoices/${invoiceId}`,
    data
  );

  return response.data;
};

// ADD INVOICE ITEM
export const addInvoiceItem = async (
  companyId: string,
  invoiceId: string,
  data: AddInvoiceItemDto
): Promise<Invoice> => {
  const response = await axiosInstance.post<Invoice>(
    `/companies/${companyId}/invoices/${invoiceId}/items`,
    data
  );

  return response.data;
};

// UPDATE INVOICE ITEM
export const updateInvoiceItem = async (
  companyId: string,
  invoiceId: string,
  itemId: string,
  data: UpdateInvoiceItemDto
): Promise<Invoice> => {
  const response = await axiosInstance.put<Invoice>(
    `/companies/${companyId}/invoices/${invoiceId}/items/${itemId}`,
    data
  );

  return response.data;
};

// REMOVE INVOICE ITEM
export const removeInvoiceItem = async (
  companyId: string,
  invoiceId: string,
  itemId: string,
  version: number
): Promise<Invoice> => {
  const response = await axiosInstance.delete<Invoice>(
    `/companies/${companyId}/invoices/${invoiceId}/items/${itemId}`,
    {
      params: { version },
    }
  );

  return response.data;
};

// ISSUE INVOICE
export const issueInvoice = async (
  companyId: string,
  invoiceId: string,
  version: number
): Promise<InvoiceResponse> => {
  const response = await axiosInstance.patch<InvoiceResponse>(
    `/companies/${companyId}/invoices/${invoiceId}/issue`,
    null,
    {
      params: { version },
    }
  );

  return response.data;
};
