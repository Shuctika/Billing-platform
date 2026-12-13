export interface Company {
  id: string;
  name: string;
  companyCode: string;
  email: string;
  phone: string;
  gstNumber?: string | null;
  address: string;
  isActive: boolean;
}

export interface CreateCompanyDto {
  name: string;
  companyCode: string;
  email: string;
  phone: string;
  gstNumber?: string;
  address: string;
}

export interface UpdateCompanyDto {
  name: string;
  email: string;
  phone: string;
  gstNumber?: string;
  address: string;
}