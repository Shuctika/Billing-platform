import axiosInstance from "../../../api/axiosInstance";
import type {
  Company,
  CreateCompanyDto,
  UpdateCompanyDto,
} from "../types/companyTypes";

export const getCompanies = async (): Promise<Company[]> => {
  const response = await axiosInstance.get<Company[]>("/companies");
  console.log("Companies response:", response.data);
  return response.data;
};

export const createCompany = async (
  data: CreateCompanyDto
): Promise<Company> => {
  const response = await axiosInstance.post<Company>("/companies", data);
  return response.data;
};

export const updateCompany = async (
  companyId: string,
  data: UpdateCompanyDto
): Promise<Company> => {
  const response = await axiosInstance.put<Company>(
    `/companies/${companyId}`,
    data
  );
  return response.data;
};