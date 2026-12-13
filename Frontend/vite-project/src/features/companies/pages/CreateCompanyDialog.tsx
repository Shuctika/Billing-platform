
import { useEffect } from "react";
import {
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  TextField,
} from "@mui/material";
import { Controller, useForm } from "react-hook-form";
import { z } from "zod";
import { zodResolver } from "@hookform/resolvers/zod";

import type { Company } from "../types/companyTypes";
import { useCreateCompany } from "../hooks/useCreateCompany";
import { useUpdateCompany } from "../hooks/useUpdateCompany";

const companySchema = z.object({
  name: z.string().min(1, "Company name is required"),
  companyCode: z.string().min(1, "Company code is required"),
  email: z.string().email("Enter a valid email"),
  phone: z.string().min(1, "Phone is required"),
  gstNumber: z.string().optional(),
  address: z.string().min(1, "Address is required"),
});

type CompanyFormData = z.infer<typeof companySchema>;

interface Props {
  open: boolean;
  onClose: () => void;
  company?: Company | null;
}

const CreateCompanyDialog = ({ open, onClose, company }: Props) => {
  const createMutation = useCreateCompany();
  const updateMutation = useUpdateCompany();

  const isEditing = Boolean(company);
  const isPending = createMutation.isPending || updateMutation.isPending;

  const {
    control,
    handleSubmit,
    reset,
  } = useForm<CompanyFormData>({
    resolver: zodResolver(companySchema),
    defaultValues: {
      name: "",
      companyCode: "",
      email: "",
      phone: "",
      gstNumber: "",
      address: "",
    },
  });

  useEffect(() => {
    reset({
      name: company?.name ?? "",
      companyCode: company?.companyCode ?? "",
      email: company?.email ?? "",
      phone: company?.phone ?? "",
      gstNumber: company?.gstNumber ?? "",
      address: company?.address ?? "",
    });
  }, [company, open, reset]);

  const onSubmit = (data: CompanyFormData) => {
    if (company) {
      const { companyCode, ...updateData } = data;

      updateMutation.mutate(
        { companyId: company.id, data: updateData },
        { onSuccess: onClose }
      );
    } else {
      createMutation.mutate(data, {
        onSuccess: onClose,
      });
    }
  };

  const fields = [
    { name: "name", label: "Company Name" },
    { name: "companyCode", label: "Company Code" },
    { name: "email", label: "Email" },
    { name: "phone", label: "Phone" },
    { name: "gstNumber", label: "GST Number" },
    { name: "address", label: "Address" },
  ] as const;

  return (
    <Dialog open={open} onClose={onClose} fullWidth maxWidth="sm">
      <DialogTitle>
        {isEditing ? "Edit Company" : "Add Company"}
      </DialogTitle>

      <DialogContent>
        {fields
          .filter((field) => !isEditing || field.name !== "companyCode")
          .map((field) => (
            <Controller
              key={field.name}
              name={field.name}
              control={control}
              render={({ field: inputField, fieldState }) => (
                <TextField
                  {...inputField}
                  label={field.label}
                  fullWidth
                  margin="normal"
                  multiline={field.name === "address"}
                  error={!!fieldState.error}
                  helperText={fieldState.error?.message}
                  sx={{ mt: 2 }}
                />
              )}
            />
          ))}
      </DialogContent>

      <DialogActions sx={{ px: 3, pb: 2 }}>
        <Button onClick={onClose} disabled={isPending}>
          Cancel
        </Button>

        <Button
          variant="contained"
          onClick={handleSubmit(onSubmit)}
          disabled={isPending}
        >
          {isPending
            ? "Saving..."
            : isEditing
              ? "Update Company"
              : "Create Company"}
        </Button>
      </DialogActions>
    </Dialog>
  );
};

export default CreateCompanyDialog;
