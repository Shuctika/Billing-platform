import { useEffect, useState } from "react";
import { useForm, useFieldArray, Controller, useWatch } from "react-hook-form";

import {
  updateInvoice,
  addInvoiceItem,
  updateInvoiceItem,
  removeInvoiceItem,
} from "../api/invoiceApi";

import type { InvoiceItemResponse } from "../types/invoiceTypes";
import { zodResolver } from "@hookform/resolvers/zod";

import {
  invoiceSchema,
  type InvoiceFormValues,
  type InvoiceItemFormValues,
} from "../../../schemas/invoiceSchema";

import {
  Alert,
  Autocomplete,
  Box,
  Button,
  CircularProgress,
  Divider,
  MenuItem,
  Paper,
  TextField,
  Typography,
} from "@mui/material";

import { useQuery, useQueryClient } from "@tanstack/react-query";

import { getInvoiceById, getNextInvoiceNumber } from "../api/invoiceApi";

import { useCustomers } from "../hooks/useCustomers";
import { useProducts } from "../hooks/useProducts";
import { useCreateInvoice } from "../hooks/useCreateInvoice";

import type { CreateInvoiceDto } from "../types/invoiceTypes";
import type { ItemType } from "../types/productTypes";
import axios from "axios";

// --------------------------------------------------
// TYPES
// --------------------------------------------------

interface Props {
  mode: "create" | "edit";
  invoiceId: string | null;
  companyId: string;
  onCancel: () => void;
  onSuccess: () => void;
}

interface ProductOption {
  id: string;
  name: string;
  productCode: string;
  description?: string | null;
  itemType: string | number;
  accountCode: string;
  unitPrice: number;
  taxRate: number;
  isActive: boolean;
}

interface NewCustomerForm {
  name: string;
  email: string;
  phone: string;
  gstNumber: string;
  billingAddress: string;
}

type SubmitAction = "list" | "new";

// --------------------------------------------------
// HELPERS
// --------------------------------------------------

const formatCurrency = (amount: number, currency: string) =>
  new Intl.NumberFormat("en-IN", {
    style: "currency",
    currency,
  }).format(amount);

const toDateInputValue = (date?: string) => (date ? date.slice(0, 10) : "");

const emptyCustomer: NewCustomerForm = {
  name: "",
  email: "",
  phone: "",
  gstNumber: "",
  billingAddress: "",
};

const getItemType = (value: string | number): ItemType => {
  const normalizedValue = String(value).toLowerCase();

  return normalizedValue === "service" || normalizedValue === "2" ? 2 : 1;
};

const defaultInvoiceValues: InvoiceFormValues = {
  customerId: "",
  isNewCustomer: false,
  newCustomer: emptyCustomer,
  purchaseDate: "",
  dueDate: "",
  currency: "INR",
  notes: "",
  items: [],
};

const createDefaultInvoiceItem = (): InvoiceItemFormValues => ({
  invoiceItemId: "",
  productId: null,
  itemName: "",
  itemType: 1,
  description: "",
  accountCode: "",
  quantity: 1,
  unitPrice: 0,
  taxRate: 0,
});

// --------------------------------------------------
// COMPONENT
// --------------------------------------------------

const InvoiceForm = ({
  mode,
  invoiceId,
  companyId,
  onCancel,
  onSuccess,
}: Props) => {
  const queryClient = useQueryClient();

  // ------------------------------------------------
  // FETCH CUSTOMERS
  // ------------------------------------------------

  const {
    data: customers = [],
    isLoading: customersLoading,
    isError: customersError,
  } = useCustomers(companyId);

  // ------------------------------------------------
  // FETCH PRODUCTS
  // ------------------------------------------------

  const {
    data: products = [],
    isLoading: productsLoading,
    isError: productsError,
  } = useProducts(companyId);

  // ------------------------------------------------
  // FETCH EXISTING INVOICE
  // ------------------------------------------------

  const {
    data: invoice,
    isLoading: invoiceLoading,
    isError: invoiceError,
  } = useQuery({
    queryKey: ["invoice", companyId, invoiceId],
    queryFn: () => getInvoiceById(companyId, invoiceId!),
    enabled: mode === "edit" && Boolean(invoiceId),
  });

  // ------------------------------------------------
  // FETCH NEXT INVOICE NUMBER
  // ------------------------------------------------

  const { data: nextInvoiceNumber, isLoading: numberLoading } = useQuery({
    queryKey: ["nextInvoiceNumber", companyId],
    queryFn: () => getNextInvoiceNumber(companyId),
    enabled: mode === "create",
  });

  // ------------------------------------------------
  // MUTATION
  // ------------------------------------------------

  const createInvoiceMutation = useCreateInvoice(companyId);

  //form validation

  const handleAddItem = () => {
    const items = getValues("items");
    const lastItem = items[items.length - 1];

    if (!lastItem) {
      append(createDefaultInvoiceItem());
      return;
    }

    // Prevent adding another panel if the current last panel is empty.
    const isLastItemEmpty =
      !lastItem.itemName.trim() &&
      !lastItem.description.trim() &&
      !lastItem.accountCode.trim() &&
      lastItem.unitPrice === 0;

    if (isLastItemEmpty) {
      return;
    }

    append(createDefaultInvoiceItem());
  };

  const handleRemoveItem = (index: number) => {
    remove(index);
  };

  const {
    control,
    handleSubmit,
    reset,
    resetField,
    setValue,
    getValues,
    formState: { errors, isSubmitting },
  } = useForm<InvoiceFormValues>({
    resolver: zodResolver(invoiceSchema),
    defaultValues: defaultInvoiceValues,
    mode: "onBlur",
    reValidateMode: "onChange",
  });

  const { fields, append, remove } = useFieldArray({
    control,
    name: "items",
  });

  const customerId = useWatch({
    control,
    name: "customerId",
  });

  const selectedCustomer = customers.find(
    (customer) => customer.id === customerId,
  );
  const isNewCustomer = useWatch({
    control,
    name: "isNewCustomer",
  });

  const watchedItems =
    useWatch({
      control,
      name: "items",
    }) ?? [];

  const currency = useWatch({
    control,
    name: "currency",
  });

  //calculationss

  const subTotal = watchedItems.reduce(
    (total, item) => total + item.quantity * item.unitPrice,
    0,
  );

  const taxAmount = watchedItems.reduce(
    (total, item) =>
      total + (item.quantity * item.unitPrice * item.taxRate) / 100,
    0,
  );

  const totalAmount = subTotal + taxAmount;

  const handleAddNewCustomer = () => {
    setValue("isNewCustomer", true, {
      shouldDirty: true,
    });

    setValue("customerId", "", {
      shouldDirty: true,
      shouldValidate: true,
    });

    resetField("newCustomer");
  };

  const handleRemoveNewCustomer = () => {
    setValue("isNewCustomer", false, {
      shouldDirty: true,
    });

    resetField("newCustomer");
  };

  const handleCustomerChange = (value: string) => {
    setValue("customerId", value, {
      shouldDirty: true,
      shouldValidate: true,
    });

    setValue("isNewCustomer", false, {
      shouldDirty: true,
    });

    resetField("newCustomer");
  };

  const handleProductSelection = (
    index: number,
    product: ProductOption | null,
  ) => {
    const prefix = `items.${index}` as const;

    if (!product) {
      setValue(`${prefix}.productId`, null);
      setValue(`${prefix}.itemName`, "");
      setValue(`${prefix}.itemType`, 1);
      setValue(`${prefix}.description`, "");
      setValue(`${prefix}.accountCode`, "");
      setValue(`${prefix}.unitPrice`, 0);
      setValue(`${prefix}.taxRate`, 0);
      return;
    }

    setValue(`${prefix}.productId`, product.id, {
      shouldDirty: true,
    });

    setValue(`${prefix}.itemName`, product.name, {
      shouldDirty: true,
      shouldValidate: true,
    });

    setValue(`${prefix}.itemType`, getItemType(product.itemType));

    setValue(`${prefix}.description`, product.description ?? "");

    setValue(`${prefix}.accountCode`, product.accountCode);
    setValue(`${prefix}.unitPrice`, product.unitPrice);
    setValue(`${prefix}.taxRate`, product.taxRate);
  };

  const saveInvoice = async (
    values: InvoiceFormValues,
    action: "list" | "new",
  ) => {
    setSubmitError("");

    try {
      // =========================================
      // EDIT EXISTING INVOICE
      // =========================================

      if (mode === "edit") {
        if (!invoice || !invoiceId) {
          throw new Error("Invoice details are not available.");
        }

        // 1. Update invoice details.
        const updatedInvoice = await updateInvoice(companyId, invoiceId, {
          customerId: values.customerId,
          purchaseDate: values.purchaseDate,
          dueDate: values.dueDate,
          currency: values.currency,
          notes: values.notes,
          version: invoice.version,
        });
        console.log("UPDATED RESPONSE:", updatedInvoice);

        let currentVersion = updatedInvoice.version;

        // 2. Identify removed items.
        const currentItemIds = new Set(
          values.items.map((item) => item.invoiceItemId).filter(Boolean),
        );

        const removedItems = invoice.items.filter(
          (item) => !currentItemIds.has(item.id),
        );

        // 3. Remove deleted items.
        for (const item of removedItems) {
          const response = await removeInvoiceItem(
            companyId,
            invoiceId,
            item.id,
            currentVersion,
          );

          currentVersion = response.version;
        }

        // 4. Update existing items or add new items.
        for (const item of values.items) {
          const itemData = {
            productId: item.productId || undefined,
            productName: item.itemName,
            itemType: item.itemType,
            description: item.description,
            accountCode: item.accountCode,
            quantity: item.quantity,
            unitPrice: item.unitPrice,
            taxRate: item.taxRate,
          };

          if (item.invoiceItemId) {
            const originalItem = invoice.items.find(
              (original) => original.id === item.invoiceItemId,
            );

            // Update only if the item has changed.
            if (originalItem && hasItemChanged(item, originalItem)) {
              const response = await updateInvoiceItem(
                companyId,
                invoiceId,
                item.invoiceItemId,
                {
                  ...itemData,
                  version: currentVersion,
                },
              );

              currentVersion = response.version;
            }
          } else {
            // Add new item.
            const response = await addInvoiceItem(companyId, invoiceId, {
              ...itemData,
              version: currentVersion,
            });

            currentVersion = response.version;
          }
        }

        // 5. Refresh cached data.
        await Promise.all([
          queryClient.invalidateQueries({
            queryKey: ["invoices", companyId],
          }),

          queryClient.invalidateQueries({
            queryKey: ["invoice", companyId, invoiceId],
          }),
        ]);

        // 6. Navigate back to invoice list.
        onSuccess();
        return;
      }

      // =========================================
      // CREATE NEW INVOICE
      // =========================================

      const invoiceData: CreateInvoiceDto = {
        ...(values.isNewCustomer
          ? { newCustomer: values.newCustomer }
          : { customerId: values.customerId }),

        purchaseDate: values.purchaseDate,
        dueDate: values.dueDate,
        currency: values.currency,
        notes: values.notes,

        items: values.items.map((item) => ({
          productId: item.productId || undefined,
          productName: item.itemName,
          itemType: item.itemType,
          description: item.description,
          accountCode: item.accountCode,
          quantity: item.quantity,
          unitPrice: item.unitPrice,
          taxRate: item.taxRate,
        })),
      };

      await createInvoiceMutation.mutateAsync(invoiceData);

      await Promise.all([
        queryClient.invalidateQueries({
          queryKey: ["invoices", companyId],
        }),

        queryClient.invalidateQueries({
          queryKey: ["customers", companyId],
        }),

        queryClient.invalidateQueries({
          queryKey: ["products", companyId],
        }),

        queryClient.invalidateQueries({
          queryKey: ["nextInvoiceNumber", companyId],
        }),
      ]);

      if (action === "list") {
        onSuccess();
        return;
      }

      reset(defaultInvoiceValues);
    } catch (error) {
      console.error("Failed to save invoice:", error);

      // Refresh data because some earlier requests
      // might already have succeeded.
      if (mode === "edit" && invoiceId) {
        await Promise.all([
          queryClient.invalidateQueries({
            queryKey: ["invoice", companyId, invoiceId],
          }),

          queryClient.invalidateQueries({
            queryKey: ["invoices", companyId],
          }),
        ]);
      }

      if (axios.isAxiosError(error)) {
        console.error("API error:", error.response?.data);
        console.error("Status:", error.response?.status);

        setSubmitError(
          error.response?.data?.message ??
            error.response?.data?.title ??
            "Invoice update failed.",
        );
      } else {
        console.error("Unexpected error:", error);

        setSubmitError(
          error instanceof Error ? error.message : "Something went wrong.",
        );
      }
    }
  };

  const handleInvoiceSubmit = (action: SubmitAction) => {
    return () => {
      handleSubmit((values) => saveInvoice(values, action))();
    };
  };

  // ------------------------------------------------
  // Update Item has changed
  // ------------------------------------------------
  const hasItemChanged = (
    current: InvoiceItemFormValues,
    original: InvoiceItemResponse,
  ): boolean => {
    return (
      current.productId !== original.productId ||
      current.itemName !== original.itemName ||
      current.itemType !== Number(original.itemType) ||
      current.description !== (original.description ?? "") ||
      current.accountCode !== original.accountCode ||
      current.quantity !== original.quantity ||
      current.unitPrice !== original.unitPrice ||
      current.taxRate !== original.taxRate
    );
  };

  // ------------------------------------------------
  // FORM STATE
  // ------------------------------------------------

  const [submitError, setSubmitError] = useState("");

  // ------------------------------------------------
  // POPULATE FORM
  // ------------------------------------------------

  useEffect(() => {
    if (mode === "create") {
      reset(defaultInvoiceValues);
      setSubmitError("");
      return;
    }

    if (mode === "edit" && invoice) {
      const supportedCurrencies = ["INR", "USD", "GBP", "EUR"] as const;

      const currency = supportedCurrencies.includes(
        invoice.currency as (typeof supportedCurrencies)[number],
      )
        ? (invoice.currency as InvoiceFormValues["currency"])
        : "INR";

      reset({
        ...defaultInvoiceValues,

        customerId: invoice.customerId,
        purchaseDate: toDateInputValue(invoice.purchaseDate),
        dueDate: toDateInputValue(invoice.dueDate),
        currency,
        notes: invoice.notes ?? "",

        items: invoice.items.map((item) => ({
          invoiceItemId: item.id,
          productId: item.productId || null,
          itemName: item.itemName ?? "",
          itemType: getItemType(item.itemType ?? "Product"),
          description: item.description ?? "",
          accountCode: item.accountCode ?? "",
          quantity: item.quantity,
          unitPrice: item.unitPrice,
          taxRate: item.taxRate,
        })),
      });

      setSubmitError("");
    }
  }, [mode, invoice, reset]);

  // ------------------------------------------------
  // LOADING STATE
  // ------------------------------------------------

  if (
    customersLoading ||
    productsLoading ||
    (mode === "edit" && invoiceLoading) ||
    (mode === "create" && numberLoading)
  ) {
    return (
      <Box
        sx={{
          display: "flex",
          justifyContent: "center",
          py: 6,
        }}
      >
        <CircularProgress />
      </Box>
    );
  }

  // ------------------------------------------------
  // ERROR STATES
  // ------------------------------------------------

  if (customersError || productsError) {
    return (
      <Paper sx={{ p: 3 }}>
        <Alert severity="error">
          Failed to load customers or products. Please try again.
        </Alert>

        <Button onClick={onCancel} sx={{ mt: 2 }}>
          Back
        </Button>
      </Paper>
    );
  }

  if (mode === "edit" && (invoiceError || !invoice)) {
    return (
      <Paper sx={{ p: 3 }}>
        <Alert severity="error">Failed to load invoice details.</Alert>

        <Button onClick={onCancel} sx={{ mt: 2 }}>
          Back
        </Button>
      </Paper>
    );
  }

  // ------------------------------------------------
  // FORM UI
  // ------------------------------------------------

  return (
    <Paper
      elevation={0}
      sx={{
        p: { xs: 2, md: 3 },
        border: "1px solid #E8ECF2",
        borderRadius: 2.5,
      }}
    >
      {/* HEADER */}

      <Box
        sx={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: "center",
          mb: 3,
        }}
      >
        <Box>
          <Typography variant="h5" sx={{ fontWeight: 700 }}>
            {mode === "create" ? "Create Invoice" : "Edit Invoice"}
          </Typography>

          <Typography variant="body2" color="text.secondary">
            {mode === "create"
              ? "Add customer details and invoice items."
              : "Update your draft invoice details."}
          </Typography>
        </Box>

        <Button
          variant="outlined"
          onClick={onCancel}
          disabled={createInvoiceMutation.isPending}
        >
          Cancel
        </Button>
      </Box>

      <Divider sx={{ mb: 3 }} />

      {/* INVOICE INFORMATION */}

      <Typography variant="h6" sx={{ fontWeight: 600, mb: 2 }}>
        Invoice Information
      </Typography>

      <Box
        sx={{
          display: "grid",
          gridTemplateColumns: {
            xs: "1fr",
            md: "1fr 1fr",
          },
          gap: 2,
        }}
      >
        <TextField
          label="Invoice Number"
          value={
            mode === "create"
              ? (nextInvoiceNumber ?? "")
              : (invoice?.invoiceNumber ?? "")
          }
          disabled
          fullWidth
        />

        <Controller
          name="purchaseDate"
          control={control}
          render={({ field, fieldState: { error } }) => (
            <TextField
              {...field}
              label="Invoice Date"
              type="date"
              slotProps={{
                inputLabel: { shrink: true },
              }}
              error={!!error}
              helperText={error?.message}
              fullWidth
              required
            />
          )}
        />

        <Controller
          name="dueDate"
          control={control}
          render={({ field, fieldState: { error } }) => (
            <TextField
              {...field}
              label="Due Date"
              type="date"
              slotProps={{
                inputLabel: { shrink: true },
              }}
              error={!!error}
              helperText={error?.message}
              fullWidth
              required
            />
          )}
        />

        <Controller
          name="currency"
          control={control}
          render={({ field, fieldState: { error } }) => (
            <TextField
              {...field}
              select
              label="Currency"
              error={!!error}
              helperText={error?.message}
              fullWidth
            >
              {["INR", "USD", "GBP", "EUR"].map((value) => (
                <MenuItem key={value} value={value}>
                  {value}
                </MenuItem>
              ))}
            </TextField>
          )}
        />
      </Box>

      {/* CUSTOMER INFORMATION */}

      <Divider sx={{ my: 3 }} />

      <Box
        sx={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: "center",
          mb: 2,
          flexWrap: "wrap",
          gap: 1,
        }}
      >
        <Typography variant="h6" sx={{ fontWeight: 600 }}>
          Customer Information
        </Typography>

        {mode === "create" && !isNewCustomer && (
          <Button variant="outlined" onClick={handleAddNewCustomer}>
            + Add New Customer
          </Button>
        )}
      </Box>

      {!isNewCustomer ? (
        <>
          <Controller
            name="customerId"
            control={control}
            render={({ field, fieldState: { error } }) => (
              <TextField
                {...field}
                select
                fullWidth
                label="Select Customer"
                onChange={(event) => handleCustomerChange(event.target.value)}
                error={!!error}
                helperText={error?.message}
              >
                {customers.map((customer) => (
                  <MenuItem key={customer.id} value={customer.id}>
                    {customer.name}
                  </MenuItem>
                ))}
              </TextField>
            )}
          />

          {selectedCustomer && (
            <Paper
              variant="outlined"
              sx={{
                p: 2,
                mt: 2,
                bgcolor: "background.default",
              }}
            >
              <Typography sx={{ fontWeight: 600, mb: 2 }}>
                Customer Details
              </Typography>

              <Box
                sx={{
                  display: "grid",
                  gridTemplateColumns: {
                    xs: "1fr",
                    md: "1fr 1fr",
                  },
                  gap: 2,
                }}
              >
                <Box>
                  <Typography variant="caption" color="text.secondary">
                    Customer Name
                  </Typography>
                  <Typography>{selectedCustomer.name}</Typography>
                </Box>

                <Box>
                  <Typography variant="caption" color="text.secondary">
                    Email
                  </Typography>
                  <Typography>
                    {selectedCustomer.email || "Not provided"}
                  </Typography>
                </Box>

                <Box>
                  <Typography variant="caption" color="text.secondary">
                    Phone
                  </Typography>
                  <Typography>
                    {selectedCustomer.phone || "Not provided"}
                  </Typography>
                </Box>

                <Box>
                  <Typography variant="caption" color="text.secondary">
                    GST Number
                  </Typography>
                  <Typography>
                    {selectedCustomer.gstNumber || "Not provided"}
                  </Typography>
                </Box>

                <Box sx={{ gridColumn: "1 / -1" }}>
                  <Typography variant="caption" color="text.secondary">
                    Billing Address
                  </Typography>
                  <Typography>{selectedCustomer.billingAddress}</Typography>
                </Box>
              </Box>
            </Paper>
          )}
        </>
      ) : (
        <Paper
          variant="outlined"
          sx={{
            p: 2,
            borderRadius: 2,
            bgcolor: "background.default",
          }}
        >
          <Box
            sx={{
              display: "flex",
              justifyContent: "space-between",
              alignItems: "center",
              mb: 2,
            }}
          >
            <Typography sx={{ fontWeight: 600 }}>New Customer</Typography>

            <Button
              color="error"
              size="small"
              onClick={handleRemoveNewCustomer}
            >
              Remove
            </Button>
          </Box>

          <Box
            sx={{
              display: "grid",
              gridTemplateColumns: {
                xs: "1fr",
                md: "1fr 1fr",
              },
              gap: 2,
            }}
          >
            <Controller
              name="newCustomer.name"
              control={control}
              render={({ field, fieldState: { error } }) => (
                <TextField
                  {...field}
                  label="Customer Name"
                  required
                  error={!!error}
                  helperText={error?.message}
                  fullWidth
                />
              )}
            />

            <Controller
              name="newCustomer.email"
              control={control}
              render={({ field, fieldState: { error } }) => (
                <TextField
                  {...field}
                  label="Email"
                  type="email"
                  error={!!error}
                  helperText={error?.message}
                  fullWidth
                />
              )}
            />

            <Controller
              name="newCustomer.phone"
              control={control}
              render={({ field }) => (
                <TextField {...field} label="Phone" fullWidth />
              )}
            />

            <Controller
              name="newCustomer.gstNumber"
              control={control}
              render={({ field }) => (
                <TextField {...field} label="GST Number" fullWidth />
              )}
            />

            <Controller
              name="newCustomer.billingAddress"
              control={control}
              render={({ field, fieldState: { error } }) => (
                <TextField
                  {...field}
                  label="Billing Address"
                  required
                  error={!!error}
                  helperText={error?.message}
                  multiline
                  minRows={3}
                  fullWidth
                  sx={{ gridColumn: "1 / -1" }}
                />
              )}
            />
          </Box>
        </Paper>
      )}

      {/* INVOICE ITEMS */}

      <Divider sx={{ my: 3 }} />

      <Box
        sx={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: "center",
          mb: 2,
        }}
      >
        <Typography variant="h6" sx={{ fontWeight: 600 }}>
          Invoice Items
        </Typography>

        <Button variant="outlined" onClick={handleAddItem}>
          Add Item
        </Button>
      </Box>

      {/* ARRAY-LEVEL VALIDATION */}

      {(errors.items?.root?.message || errors.items?.message) && (
        <Alert severity="error" sx={{ mb: 2 }}>
          {errors.items?.root?.message || errors.items?.message}
        </Alert>
      )}

      {/* EMPTY STATE */}

      {fields.length === 0 && (
        <Paper
          variant="outlined"
          sx={{
            p: 3,
            textAlign: "center",
            bgcolor: "#FAFBFC",
          }}
        >
          <Typography color="text.secondary">
            No items added yet. Click Add Item to get started.
          </Typography>
        </Paper>
      )}

      {/* INVOICE ITEM ROWS */}

      {fields.map((field, index) => {
        const item = watchedItems[index];

        if (!item) return null;

        const availableProducts = products.filter(
          (product) => product.isActive || product.id === item.productId,
        );

        const selectedProduct =
          availableProducts.find((product) => product.id === item.productId) ??
          null;

        return (
          <Paper key={field.id} variant="outlined" sx={{ p: 2, mb: 2 }}>
            {/* ITEM HEADER */}

            <Box
              sx={{
                display: "flex",
                justifyContent: "space-between",
                alignItems: "center",
                mb: 2,
              }}
            >
              <Typography sx={{ fontWeight: 600 }}>Item {index + 1}</Typography>

              <Button
                color="error"
                size="small"
                onClick={() => handleRemoveItem(index)}
              >
                Remove
              </Button>
            </Box>

            {/* ITEM FIELDS */}

            <Box
              sx={{
                display: "grid",
                gridTemplateColumns: {
                  xs: "1fr",
                  md: "2fr 1fr 1fr",
                },
                gap: 2,
              }}
            >
              {/* PRODUCT / SERVICE */}

              <Controller
                name={`items.${index}.itemName`}
                control={control}
                render={({ field: nameField, fieldState: { error } }) => (
                  <Autocomplete<ProductOption, false, false, true>
                    freeSolo
                    options={availableProducts}
                    value={selectedProduct}
                    inputValue={nameField.value ?? ""}
                    getOptionLabel={(option) =>
                      typeof option === "string" ? option : option.name
                    }
                    isOptionEqualToValue={(option, value) =>
                      typeof value !== "string" && option.id === value.id
                    }
                    onChange={(_, value) => {
                      if (typeof value === "string") {
                        setValue(`items.${index}.productId`, null, {
                          shouldDirty: true,
                        });

                        nameField.onChange(value);
                        return;
                      }

                      if (value) {
                        handleProductSelection(index, value);
                        return;
                      }

                      setValue(`items.${index}.productId`, null, {
                        shouldDirty: true,
                      });

                      nameField.onChange("");
                    }}
                    onInputChange={(_, value, reason) => {
                      if (reason === "input" || reason === "clear") {
                        nameField.onChange(value);

                        setValue(`items.${index}.productId`, null, {
                          shouldDirty: true,
                        });
                      }
                    }}
                    renderInput={(params) => (
                      <TextField
                        {...params}
                        label="Product / Service"
                        placeholder="Search or enter product name"
                        error={!!error}
                        helperText={error?.message}
                        fullWidth
                      />
                    )}
                  />
                )}
              />

              {/* QUANTITY */}

              <Controller
                name={`items.${index}.quantity`}
                control={control}
                render={({ field, fieldState: { error } }) => (
                  <TextField
                    {...field}
                    value={field.value ?? ""}
                    label="Quantity"
                    type="number"
                    slotProps={{
                      htmlInput: {
                        min: 0.01,
                        step: 0.01,
                      },
                    }}
                    onChange={(event) =>
                      field.onChange(
                        event.target.value === ""
                          ? 0
                          : Number(event.target.value),
                      )
                    }
                    error={!!error}
                    helperText={error?.message}
                    fullWidth
                  />
                )}
              />

              {/* UNIT PRICE */}

              <Controller
                name={`items.${index}.unitPrice`}
                control={control}
                render={({ field, fieldState: { error } }) => (
                  <TextField
                    {...field}
                    value={field.value ?? ""}
                    label="Unit Price"
                    type="number"
                    slotProps={{
                      htmlInput: {
                        min: 0,
                        step: 0.01,
                      },
                    }}
                    onChange={(event) =>
                      field.onChange(
                        event.target.value === ""
                          ? 0
                          : Number(event.target.value),
                      )
                    }
                    error={!!error}
                    helperText={error?.message}
                    fullWidth
                  />
                )}
              />

              {/* TAX RATE */}

              <Controller
                name={`items.${index}.taxRate`}
                control={control}
                render={({ field, fieldState: { error } }) => (
                  <TextField
                    {...field}
                    value={field.value ?? ""}
                    label="Tax Rate (%)"
                    type="number"
                    slotProps={{
                      htmlInput: {
                        min: 0,
                        max: 100,
                        step: 0.01,
                      },
                    }}
                    onChange={(event) =>
                      field.onChange(
                        event.target.value === ""
                          ? 0
                          : Number(event.target.value),
                      )
                    }
                    error={!!error}
                    helperText={error?.message}
                    fullWidth
                  />
                )}
              />

              {/* ACCOUNT CODE */}

              <Controller
                name={`items.${index}.accountCode`}
                control={control}
                render={({ field, fieldState: { error } }) => (
                  <TextField
                    {...field}
                    label="Account Code"
                    error={!!error}
                    helperText={error?.message}
                    fullWidth
                  />
                )}
              />

              {/* ITEM TYPE */}

              <Controller
                name={`items.${index}.itemType`}
                control={control}
                render={({ field, fieldState: { error } }) => (
                  <TextField
                    select
                    label="Item Type"
                    value={field.value}
                    onChange={(event) =>
                      field.onChange(Number(event.target.value))
                    }
                    error={!!error}
                    helperText={error?.message}
                    fullWidth
                  >
                    <MenuItem value={1}>Product</MenuItem>
                    <MenuItem value={2}>Service</MenuItem>
                  </TextField>
                )}
              />

              {/* DESCRIPTION */}

              <Controller
                name={`items.${index}.description`}
                control={control}
                render={({ field, fieldState: { error } }) => (
                  <TextField
                    {...field}
                    label="Description"
                    error={!!error}
                    helperText={error?.message}
                    fullWidth
                    multiline
                    minRows={2}
                    sx={{
                      gridColumn: {
                        xs: "auto",
                        md: "1 / -1",
                      },
                    }}
                  />
                )}
              />
            </Box>

            {/* INDIVIDUAL ITEM TOTALS */}

            <Box
              sx={{
                display: "flex",
                justifyContent: "flex-end",
                gap: 3,
                mt: 2,
                flexWrap: "wrap",
              }}
            >
              <Typography variant="body2">
                Subtotal: {formatCurrency(subTotal, currency)}
              </Typography>

              <Typography variant="body2">
                Tax: {formatCurrency(taxAmount, currency)}
              </Typography>

              <Typography sx={{ fontWeight: 600 }}>
                Total: {formatCurrency(totalAmount, currency)}
              </Typography>
            </Box>
          </Paper>
        );
      })}

      {/* INVOICE TOTALS */}

      <Divider sx={{ my: 3 }} />

      <Box
        sx={{
          display: "flex",
          justifyContent: "flex-end",
        }}
      >
        <Box sx={{ width: { xs: "100%", sm: 300 } }}>
          <Box
            sx={{
              display: "flex",
              justifyContent: "space-between",
              mb: 1,
            }}
          >
            <Typography color="text.secondary">Subtotal</Typography>

            <Typography>{formatCurrency(subTotal, currency)}</Typography>
          </Box>

          <Box
            sx={{
              display: "flex",
              justifyContent: "space-between",
              mb: 1,
            }}
          >
            <Typography color="text.secondary">Tax</Typography>

            <Typography>{formatCurrency(taxAmount, currency)}</Typography>
          </Box>

          <Divider sx={{ my: 1.5 }} />

          <Box
            sx={{
              display: "flex",
              justifyContent: "space-between",
            }}
          >
            <Typography sx={{ fontWeight: 700 }}>Total</Typography>

            <Typography sx={{ fontWeight: 700 }}>
              {formatCurrency(totalAmount, currency)}
            </Typography>
          </Box>
        </Box>
      </Box>

      {/* NOTES */}

      <Divider sx={{ my: 3 }} />

      <Typography variant="h6" sx={{ fontWeight: 600, mb: 2 }}>
        Additional Information
      </Typography>

      <Controller
        name="notes"
        control={control}
        render={({ field, fieldState: { error } }) => (
          <TextField
            {...field}
            label="Notes"
            error={!!error}
            helperText={error?.message}
            multiline
            rows={3}
            fullWidth
            placeholder="Add any additional notes for this invoice..."
          />
        )}
      />

      {/* SUBMISSION ERROR */}

      {submitError && (
        <Alert severity="error" sx={{ mt: 3 }}>
          {submitError}
        </Alert>
      )}

      {/* ACTION BUTTONS */}

      <Divider sx={{ my: 3 }} />

      <Box
        sx={{
          display: "flex",
          justifyContent: "flex-end",
          gap: 2,
          flexWrap: "wrap",
        }}
      >
        <Button
          variant="outlined"
          onClick={onCancel}
          disabled={createInvoiceMutation.isPending || isSubmitting}
        >
          Cancel
        </Button>

        {mode === "create" && (
          <Button
            variant="outlined"
            type="button"
            onClick={handleInvoiceSubmit("new")}
            disabled={createInvoiceMutation.isPending || isSubmitting}
          >
            Save & New
          </Button>
        )}

        <Button
          variant="contained"
          type="button"
          onClick={handleInvoiceSubmit("list")}
          disabled={createInvoiceMutation.isPending || isSubmitting}
        >
          {createInvoiceMutation.isPending || isSubmitting
            ? "Saving..."
            : mode === "create"
              ? "Save Invoice"
              : "Update Invoice"}
        </Button>
      </Box>
    </Paper>
  );
};

export default InvoiceForm;
