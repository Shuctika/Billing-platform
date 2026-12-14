export interface CustomerCredit {
  currency: string;
  balance: number;
}

export interface Customer {
  id: string;
  companyId: string;
  name: string;
  email?: string | null;
  phone?: string | null;
  gstNumber?: string | null;
  billingAddress: string;
  isActive: boolean;
  creditBalances: CustomerCredit[];
}

export interface CreateCustomerDto {
  name: string;
  email?: string | null;
  phone?: string | null;
  gstNumber?: string | null;
  billingAddress: string;
}