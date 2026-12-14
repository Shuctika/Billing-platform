export type ItemType = 1 | 2;



export interface Product {
  id: string;
  companyId: string;
  name: string;
  productCode: string;
  description?: string | null;
  itemType: string;
  accountCode: string;
  unitPrice: number;
  taxRate: number;
  isActive: boolean;
}

export interface CreateProductDto {
  name: string;
  productCode: string;
  description?: string | null;
  itemType: ItemType;
  accountCode: string;
  unitPrice: number;
  taxRate: number;
}