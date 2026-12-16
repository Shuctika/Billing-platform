import { useEffect } from "react";

import {
  Box,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  Divider,
  Grid,
  TextField,
  Typography,
} from "@mui/material";

import { Controller, useForm } from "react-hook-form";
import { z } from "zod";
import { zodResolver } from "@hookform/resolvers/zod";

import type { Company } from "../types/companyTypes";
import { useCreateCompany } from "../hooks/useCreateCompany";
import { useUpdateCompany } from "../hooks/useUpdateCompany";

const companySchema = z.object({
  name: z.string().trim().min(1, "Company name is required"),
  companyCode: z.string().trim().min(1, "Company code is required"),
  email: z.string().trim().email("Enter a valid email"),
  phone: z.string().trim().min(1, "Phone number is required"),
  gstNumber: z.string().optional(),
  address: z.string().trim().min(1, "Address is required"),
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

  const { control, handleSubmit, reset } = useForm<CompanyFormData>({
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
    if (!open) return;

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
        {
          companyId: company.id,
          data: updateData,
        },
        { onSuccess: onClose },
      );
    } else {
      createMutation.mutate(data, { onSuccess: onClose });
    }
  };

  const fields = [
    { name: "name", label: "Company Name", required: true },
    { name: "companyCode", label: "Company Code", required: true },
    { name: "email", label: "Email Address", required: true },
    { name: "phone", label: "Phone Number", required: true },
    { name: "gstNumber", label: "GST Number", required: false },
  ] as const;

  return (
    <Dialog
      open={open}
      onClose={isPending ? undefined : onClose}
      fullWidth
      maxWidth="sm"
      slotProps={{
        paper: {
          sx: {
            borderRadius: 3,
            p: 0.5,
          },
        },
      }}
    >
      <DialogTitle component="div" sx={{ px: 3, pt: 3, pb: 2 }}>
        <Typography
          variant="h6"
          component="h2"
          sx={{ fontWeight: 700 }}
          color="#172B4D"
        >
          {isEditing ? "Edit Company" : "Create Company"}
        </Typography>

        <Typography
          variant="body2"
          component="p"
          color="text.secondary"
          sx={{ mt: 0.5 }}
        >
          {isEditing
            ? "Update your company information."
            : "Add a company to manage its sales operations."}
        </Typography>
      </DialogTitle>

      <Divider />

      <DialogContent sx={{ px: 3, py: 2.5 }}>
        <Box component="form" onSubmit={handleSubmit(onSubmit)}>
          <Grid container spacing={2}>
            {fields
              .filter((field) => !isEditing || field.name !== "companyCode")
              .map((field) => (
                <Grid key={field.name} size={{ xs: 12, sm: 6 }}>
                  <Controller
                    name={field.name}
                    control={control}
                    render={({ field: inputField, fieldState }) => (
                      <TextField
                        {...inputField}
                        label={field.label}
                        required={field.required}
                        fullWidth
                        size="small"
                        error={Boolean(fieldState.error)}
                        helperText={fieldState.error?.message}
                        disabled={isPending}
                        sx={{
                          "& .MuiOutlinedInput-root": {
                            borderRadius: 2,
                          },
                          "& .MuiInputLabel-root": {
                            fontSize: 13,
                          },
                        }}
                      />
                    )}
                  />
                </Grid>
              ))}

            <Grid size={12}>
              <Controller
                name="address"
                control={control}
                render={({ field, fieldState }) => (
                  <TextField
                    {...field}
                    label="Business Address"
                    fullWidth
                    multiline
                    minRows={3}
                    size="small"
                    required
                    error={Boolean(fieldState.error)}
                    helperText={fieldState.error?.message}
                    disabled={isPending}
                    sx={{
                      "& .MuiOutlinedInput-root": {
                        borderRadius: 2,
                      },
                    }}
                  />
                )}
              />
            </Grid>
          </Grid>
        </Box>
      </DialogContent>

      <Divider />

      <DialogActions sx={{ px: 3, py: 2 }}>
        <Button
          onClick={onClose}
          disabled={isPending}
          sx={{
            textTransform: "none",
            color: "#667085",
            fontWeight: 600,
          }}
        >
          Cancel
        </Button>

        <Button
          variant="contained"
          disabled={isPending}
          onClick={handleSubmit(onSubmit)}
          sx={{
            px: 3,
            borderRadius: 2,
            textTransform: "none",
            fontWeight: 600,
            bgcolor: "#244B87",
            "&:hover": {
              bgcolor: "#193B70",
            },
          }}
        >
          {isPending
            ? "Saving..."
            : isEditing
              ? "Save Changes"
              : "Create Company"}
        </Button>
      </DialogActions>
    </Dialog>
  );
};

export default CreateCompanyDialog;
