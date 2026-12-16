
import type { CreateCustomerDto } from "./customerTypes";
import type { ItemType } from "./productTypes";

export interface CreateInvoiceItemDto {
  productId?: string | null;
  productName?: string;
  itemType: ItemType;
  description?: string;
  accountCode: string;
  quantity: number;
  unitPrice: number;
  taxRate: number;
}

export interface CreateInvoiceDto {
  customerId?: string;
  newCustomer?: CreateCustomerDto;
  purchaseDate: string;
  dueDate: string;
  currency: string;
  items: CreateInvoiceItemDto[];
  notes?: string;
}

export interface UpdateInvoiceDto {
  customerId: string;
  purchaseDate: string;
  dueDate: string;
  currency: string;
  notes?: string;
  version: number;
}

export interface AddInvoiceItemDto extends CreateInvoiceItemDto {
  version: number;
}

export interface UpdateInvoiceItemDto extends CreateInvoiceItemDto {
  version: number;
}

export interface InvoiceItemResponse {
  id: string;
  productId: string;
  itemName: string;
  itemType: string;
  description?: string;
  accountCode: string;
  quantity: number;
  unitPrice: number;
  netAmount: number;
  taxRate: number;
  taxAmount: number;
  totalAmount: number;
  paidAmount: number;
  dueAmount: number;
}

export interface InvoiceResponse {
  id: string;
  companyId: string;
  invoiceNumber: string;
  customerId: string;
  customerName: string;
  billingAddress: string;
  customerGstNumber?: string;
  sellerName: string;
  sellerAddress: string;
  sellerGstNumber?: string;
  purchaseDate: string;
  dueDate: string;
  currency: string;
  items: InvoiceItemResponse[];
  subTotal: number;
  taxAmount: number;
  totalAmount: number;
  paidAmount: number;
  outstandingAmount: number;
  paymentStatus: string;
  invoiceStatus: string;
  notes?: string;
  version: number;
  publicLink?: string;
  publicLinkActive: boolean;
}

export interface InvoiceItemForm {
  invoiceItemId: string;
  productId: string | null;
  itemName: string;
  itemType: ItemType;
  description: string;
  accountCode: string;
  quantity: number;
  unitPrice: number;
  taxRate: number;
}

export type Invoice = InvoiceResponse;
