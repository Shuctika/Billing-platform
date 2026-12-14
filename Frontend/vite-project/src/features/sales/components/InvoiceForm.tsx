
import { useEffect, useState } from "react";

import {
  Alert,
  Autocomplete,
  Box,
  Button,
  CircularProgress,
  Collapse,
  Divider,
  MenuItem,
  Paper,
  TextField,
  Typography,
} from "@mui/material";

import { useQuery, useQueryClient } from "@tanstack/react-query";

import {
  getInvoiceById,
  getNextInvoiceNumber,
} from "../api/invoiceApi";

import { useCustomers } from "../hooks/useCustomers";
import { useProducts } from "../hooks/useProducts";
import { useCreateInvoice } from "../hooks/useCreateInvoice";

import type { CreateInvoiceDto } from "../types/invoiceTypes";
import type { ItemType } from "../types/productTypes";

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

interface InvoiceItemForm {
  id: string;
  productId: string | null;
  itemName: string;
  itemType: ItemType;
  description: string;
  accountCode: string;
  quantity: number;
  unitPrice: number;
  taxRate: number;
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

const toDateInputValue = (date?: string) =>
  date ? date.slice(0, 10) : "";

const emptyCustomer: NewCustomerForm = {
  name: "",
  email: "",
  phone: "",
  gstNumber: "",
  billingAddress: "",
};

const getItemType = (value: string | number): ItemType => {
  const normalizedValue = String(value).toLowerCase();

  return normalizedValue === "service" || normalizedValue === "2"
    ? 2
    : 1;
};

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

  const {
    data: nextInvoiceNumber,
    isLoading: numberLoading,
  } = useQuery({
    queryKey: ["nextInvoiceNumber", companyId],
    queryFn: () => getNextInvoiceNumber(companyId),
    enabled: mode === "create",
  });

  // ------------------------------------------------
  // MUTATION
  // ------------------------------------------------

  const createInvoiceMutation = useCreateInvoice(companyId);

  // ------------------------------------------------
  // FORM STATE
  // ------------------------------------------------

  const [customerId, setCustomerId] = useState("");
  const [isAddingCustomer, setIsAddingCustomer] = useState(false);

  const [newCustomer, setNewCustomer] =
    useState<NewCustomerForm>(emptyCustomer);

  const [purchaseDate, setPurchaseDate] = useState("");
  const [dueDate, setDueDate] = useState("");
  const [currency, setCurrency] = useState("INR");
  const [notes, setNotes] = useState("");

  const [items, setItems] = useState<InvoiceItemForm[]>([]);

  const [errors, setErrors] = useState<Record<string, string>>({});
  const [submitError, setSubmitError] = useState("");

  // ------------------------------------------------
  // POPULATE FORM
  // ------------------------------------------------

  useEffect(() => {
    if (mode === "create") {
      setCustomerId("");
      setIsAddingCustomer(false);
      setNewCustomer({ ...emptyCustomer });

      setPurchaseDate("");
      setDueDate("");
      setCurrency("INR");
      setNotes("");

      setItems([]);
      setErrors({});
      setSubmitError("");

      return;
    }

    if (mode === "edit" && invoice) {
      setCustomerId(invoice.customerId);
      setIsAddingCustomer(false);

      setPurchaseDate(toDateInputValue(invoice.purchaseDate));
      setDueDate(toDateInputValue(invoice.dueDate));
      setCurrency(invoice.currency);
      setNotes(invoice.notes ?? "");

      setItems(
        invoice.items.map((item) => ({
          id: item.id,
          productId: item.productId || null,
          itemName: item.itemName ?? "",
          itemType: getItemType(item.itemType ?? "Product"),
          description: item.description ?? "",
          accountCode: item.accountCode ?? "",
          quantity: item.quantity,
          unitPrice: item.unitPrice,
          taxRate: item.taxRate,
        }))
      );
    }
  }, [mode, invoice]);

  // ------------------------------------------------
  // CUSTOMER HANDLERS
  // ------------------------------------------------

  const handleAddNewCustomer = () => {
    setCustomerId("");
    setIsAddingCustomer(true);
    setNewCustomer({ ...emptyCustomer });

    setErrors({});
    setSubmitError("");
  };

  const handleRemoveNewCustomer = () => {
    setIsAddingCustomer(false);
    setNewCustomer({ ...emptyCustomer });

    setErrors({});
    setSubmitError("");
  };

  const handleCustomerChange = (value: string) => {
    setCustomerId(value);
    setIsAddingCustomer(false);
    setNewCustomer({ ...emptyCustomer });

    setErrors((current) => ({
      ...current,
      customerId: "",
    }));

    setSubmitError("");
  };

  const handleNewCustomerChange = (
    field: keyof NewCustomerForm,
    value: string
  ) => {
    setNewCustomer((current) => ({
      ...current,
      [field]: value,
    }));

    setErrors((current) => ({
      ...current,
      [field]: "",
    }));

    setSubmitError("");
  };

  // ------------------------------------------------
  // ITEM HANDLERS
  // ------------------------------------------------

  const handleAddItem = () => {
    setItems((current) => [
      ...current,
      {
        id: crypto.randomUUID(),
        productId: null,
        itemName: "",
        itemType: 1,
        description: "",
        accountCode: "",
        quantity: 1,
        unitPrice: 0,
        taxRate: 0,
      },
    ]);

    setErrors((current) => ({
      ...current,
      items: "",
    }));
  };

  const handleRemoveItem = (itemId: string) => {
    setItems((current) =>
      current.filter((item) => item.id !== itemId)
    );
  };

  const handleItemChange = (
    itemId: string,
    field:
      | "itemName"
      | "quantity"
      | "unitPrice"
      | "taxRate"
      | "description"
      | "accountCode",
    value: string | number
  ) => {
    setItems((current) =>
      current.map((item) =>
        item.id === itemId
          ? {
              ...item,
              [field]: value,

              // Typing a new name means this is no longer
              // the previously selected product.
              ...(field === "itemName"
                ? { productId: null }
                : {}),
            }
          : item
      )
    );

    setErrors((current) => ({
      ...current,
      items: "",
    }));
  };

  const handleItemTypeChange = (
    itemId: string,
    value: string | number
  ) => {
    setItems((current) =>
      current.map((item) =>
        item.id === itemId
          ? {
              ...item,
              itemType: getItemType(value),
            }
          : item
      )
    );
  };

  // ------------------------------------------------
  // PRODUCT HANDLERS
  // ------------------------------------------------

  const handleProductChange = (
    itemId: string,
    value: ProductOption | null
  ) => {
    setItems((current) =>
      current.map((item) => {
        if (item.id !== itemId) {
          return item;
        }

        if (!value) {
          return {
            ...item,
            productId: null,
            itemName: "",
            itemType: 1,
            description: "",
            accountCode: "",
            unitPrice: 0,
            taxRate: 0,
          };
        }

        return {
          ...item,
          productId: value.id,
          itemName: value.name,
          itemType: getItemType(value.itemType),
          description: value.description ?? "",
          accountCode: value.accountCode,
          unitPrice: value.unitPrice,
          taxRate: value.taxRate,
        };
      })
    );

    setErrors((current) => ({
      ...current,
      items: "",
    }));
  };

  // ------------------------------------------------
  // FORM VALIDATION
  // ------------------------------------------------

  const validateForm = () => {
    const validationErrors: Record<string, string> = {};

    // Customer validation

    if (isAddingCustomer) {
      if (!newCustomer.name.trim()) {
        validationErrors.name = "Customer name is required.";
      }

      if (!newCustomer.billingAddress.trim()) {
        validationErrors.billingAddress =
          "Billing address is required.";
      }

      const email = newCustomer.email.trim();

      if (
        email &&
        !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)
      ) {
        validationErrors.email =
          "Enter a valid email address.";
      }
    } else if (!customerId) {
      validationErrors.customerId =
        "Please select a customer.";
    }

    // Date validation

    if (!purchaseDate) {
      validationErrors.purchaseDate =
        "Invoice date is required.";
    }

    if (!dueDate) {
      validationErrors.dueDate =
        "Due date is required.";
    }

    if (purchaseDate && dueDate && dueDate < purchaseDate) {
      validationErrors.dueDate =
        "Due date cannot be earlier than invoice date.";
    }

    // Item validation

    // Item validation

if (items.length === 0) {
  validationErrors.items = "Please add at least one invoice item.";
} else {
  items.forEach((item, index) => {
    const itemNumber = index + 1;
    const invalidFields: string[] = [];

    if (!item.itemName.trim()) {
      invalidFields.push("Product / Service Name");
    }

    if (item.itemType !== 1 && item.itemType !== 2) {
      invalidFields.push("Item Type");
    }

    if (!item.accountCode.trim()) {
      invalidFields.push("Account Code");
    }

    if (!Number.isFinite(item.quantity) || item.quantity <= 0) {
      invalidFields.push("Quantity");
    }

    if (!Number.isFinite(item.unitPrice) || item.unitPrice < 0) {
      invalidFields.push("Unit Price");
    }

    if (
      !Number.isFinite(item.taxRate) ||
      item.taxRate < 0 ||
      item.taxRate > 100
    ) {
      invalidFields.push("Tax Rate");
    }

    if (invalidFields.length > 0) {
      validationErrors.items =
        `Item ${itemNumber}: Please check ${invalidFields.join(", ")}.`;
    }
  });
}

    setErrors(validationErrors);

    return Object.keys(validationErrors).length === 0;
  };

  // ------------------------------------------------
  // SUBMIT
  // ------------------------------------------------

  const handleSubmit = async (action: SubmitAction) => {
    setSubmitError("");

    if (mode !== "create") {
      setSubmitError(
        "Invoice editing has not been connected yet."
      );
      return;
    }

    if (!validateForm()) {
      return;
    }

    try {
      const invoiceData: CreateInvoiceDto = {
        ...(isAddingCustomer
          ? {
              newCustomer: {
                name: newCustomer.name.trim(),
                email: newCustomer.email.trim() || undefined,
                phone: newCustomer.phone.trim() || undefined,
                gstNumber:
                  newCustomer.gstNumber.trim() || undefined,
                billingAddress:
                  newCustomer.billingAddress.trim(),
              },
            }
          : {
              customerId,
            }),

        purchaseDate,
        dueDate,
        currency,
        notes: notes.trim() || undefined,

        items: items.map((item) => ({
          // Existing product: send ProductId.
          // New product: leave ProductId undefined.

          productId: item.productId || undefined,

          productName: item.itemName.trim(),
          itemType: item.itemType,

          description:
            item.description.trim() || undefined,

          accountCode: item.accountCode.trim(),

          quantity: item.quantity,
          unitPrice: item.unitPrice,
          taxRate: item.taxRate,
        })),
      };

      await createInvoiceMutation.mutateAsync(invoiceData);

      await queryClient.invalidateQueries({
        queryKey: ["invoices", companyId],
      });

      await queryClient.invalidateQueries({
        queryKey: ["customers", companyId],
      });

      await queryClient.invalidateQueries({
        queryKey: ["products", companyId],
      });

      await queryClient.invalidateQueries({
        queryKey: ["nextInvoiceNumber", companyId],
      });

      if (action === "list") {
        onSuccess();
        return;
      }

      // Reset form for Save & New

      setCustomerId("");
      setIsAddingCustomer(false);
      setNewCustomer({ ...emptyCustomer });

      setPurchaseDate("");
      setDueDate("");
      setCurrency("INR");
      setNotes("");

      setItems([]);
      setErrors({});
      setSubmitError("");
    } catch (error) {
      console.error("Failed to save invoice:", error);

      setSubmitError(
        error instanceof Error
          ? error.message
          : "Failed to save invoice. Please try again."
      );
    }
  };

  // ------------------------------------------------
  // CALCULATE TOTALS
  // ------------------------------------------------

  const subTotal = items.reduce(
    (total, item) =>
      total + item.quantity * item.unitPrice,
    0
  );

  const taxAmount = items.reduce(
    (total, item) =>
      total +
      (item.quantity * item.unitPrice * item.taxRate) / 100,
    0
  );

  const totalAmount = subTotal + taxAmount;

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
        <Alert severity="error">
          Failed to load invoice details.
        </Alert>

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
              ? nextInvoiceNumber ?? ""
              : invoice?.invoiceNumber ?? ""
          }
          disabled
          fullWidth
        />

        <TextField
          label="Invoice Date"
          type="date"
          value={purchaseDate}
          onChange={(event) => {
            setPurchaseDate(event.target.value);

            setErrors((current) => ({
              ...current,
              purchaseDate: "",
            }));
          }}
          slotProps={{
            inputLabel: { shrink: true },
          }}
          error={Boolean(errors.purchaseDate)}
          helperText={errors.purchaseDate}
          fullWidth
          required
        />

        <TextField
          label="Due Date"
          type="date"
          value={dueDate}
          onChange={(event) => {
            setDueDate(event.target.value);

            setErrors((current) => ({
              ...current,
              dueDate: "",
            }));
          }}
          slotProps={{
            inputLabel: { shrink: true },
          }}
          error={Boolean(errors.dueDate)}
          helperText={errors.dueDate}
          fullWidth
          required
        />

        <TextField
          select
          label="Currency"
          value={currency}
          onChange={(event) => setCurrency(event.target.value)}
          fullWidth
        >
          {["INR", "USD", "GBP", "EUR"].map((value) => (
            <MenuItem key={value} value={value}>
              {value}
            </MenuItem>
          ))}
        </TextField>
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

        {mode === "create" && !isAddingCustomer && (
          <Button
            variant="outlined"
            onClick={handleAddNewCustomer}
          >
            + Add New Customer
          </Button>
        )}
      </Box>

      {!isAddingCustomer ? (
        <>
          {/* CUSTOMER SELECTION */}

          <TextField
            select
            label="Select Customer"
            value={customerId}
            onChange={(event) =>
              handleCustomerChange(event.target.value)
            }
            error={Boolean(errors.customerId)}
            helperText={errors.customerId}
            fullWidth
          >
            {customers.map((customer) => (
              <MenuItem key={customer.id} value={customer.id}>
                {customer.name}
              </MenuItem>
            ))}
          </TextField>

          {/* SELECTED CUSTOMER DETAILS */}

          {customerId &&
            (() => {
              const selectedCustomer = customers.find(
                (customer) => customer.id === customerId
              );

              if (!selectedCustomer) return null;

              return (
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
                      <Typography>
                        {selectedCustomer.name}
                      </Typography>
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
                      <Typography>
                        {selectedCustomer.billingAddress}
                      </Typography>
                    </Box>
                  </Box>
                </Paper>
              );
            })()}
        </>
      ) : (
        <Collapse in={isAddingCustomer}>
          <Paper
            variant="outlined"
            sx={{
              p: 2,
              borderRadius: 2,
              bgcolor: "background.default",
            }}
          >
            {/* NEW CUSTOMER HEADER */}

            <Box
              sx={{
                display: "flex",
                justifyContent: "space-between",
                alignItems: "center",
                mb: 2,
              }}
            >
              <Typography sx={{ fontWeight: 600 }}>
                New Customer
              </Typography>

              <Button
                color="error"
                size="small"
                onClick={handleRemoveNewCustomer}
              >
                Remove
              </Button>
            </Box>

            {/* NEW CUSTOMER FIELDS */}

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
                label="Customer Name"
                required
                value={newCustomer.name}
                onChange={(event) =>
                  handleNewCustomerChange("name", event.target.value)
                }
                error={Boolean(errors.name)}
                helperText={errors.name}
                fullWidth
              />

              <TextField
                label="Email"
                type="email"
                value={newCustomer.email}
                onChange={(event) =>
                  handleNewCustomerChange("email", event.target.value)
                }
                error={Boolean(errors.email)}
                helperText={errors.email}
                fullWidth
              />

              <TextField
                label="Phone"
                value={newCustomer.phone}
                onChange={(event) =>
                  handleNewCustomerChange("phone", event.target.value)
                }
                fullWidth
              />

              <TextField
                label="GST Number"
                value={newCustomer.gstNumber}
                onChange={(event) =>
                  handleNewCustomerChange("gstNumber", event.target.value)
                }
                fullWidth
              />

              <TextField
                label="Billing Address"
                required
                value={newCustomer.billingAddress}
                onChange={(event) =>
                  handleNewCustomerChange(
                    "billingAddress",
                    event.target.value
                  )
                }
                error={Boolean(errors.billingAddress)}
                helperText={errors.billingAddress}
                multiline
                minRows={3}
                fullWidth
                sx={{ gridColumn: "1 / -1" }}
              />
            </Box>
          </Paper>
        </Collapse>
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

      {errors.items && (
        <Alert severity="error" sx={{ mb: 2 }}>
          {errors.items}
        </Alert>
      )}

      {items.length === 0 && (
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

      {items.map((item, index) => {
        const lineSubtotal = item.quantity * item.unitPrice;
        const lineTax = (lineSubtotal * item.taxRate) / 100;
        const lineTotal = lineSubtotal + lineTax;

        // These variables exist only for this invoice item.

        const availableProducts = products.filter(
          (product) =>
            product.isActive || product.id === item.productId
        ) as ProductOption[];

        const selectedProduct =
          availableProducts.find(
            (product) => product.id === item.productId
          ) ?? null;

        return (
          <Paper
            key={item.id}
            variant="outlined"
            sx={{ p: 2, mb: 2 }}
          >
            {/* ITEM HEADER */}

            <Box
              sx={{
                display: "flex",
                justifyContent: "space-between",
                alignItems: "center",
                mb: 2,
              }}
            >
              <Typography sx={{ fontWeight: 600 }}>
                Item {index + 1}
              </Typography>

              <Button
                color="error"
                size="small"
                onClick={() => handleRemoveItem(item.id)}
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
              {/* PRODUCT / SERVICE AUTOCOMPLETE */}

              <Autocomplete<ProductOption, false, false, true>
                freeSolo
                options={availableProducts}
                value={selectedProduct}
                inputValue={item.itemName}
                getOptionLabel={(option) =>
                  typeof option === "string"
                    ? option
                    : option.name
                }
                isOptionEqualToValue={(option, value) =>
                  typeof value !== "string" &&
                  option.id === value.id
                }
                onChange={(_, value) => {
                  if (typeof value === "string") {
                    handleItemChange(
                      item.id,
                      "itemName",
                      value
                    );
                  } else {
                    handleProductChange(item.id, value);
                  }
                }}
                onInputChange={(_, value, reason) => {
                  if (reason === "input" || reason === "clear") {
                    handleItemChange(
                      item.id,
                      "itemName",
                      value
                    );
                  }
                }}
                renderInput={(params) => (
                  <TextField
                    {...params}
                    label="Product / Service"
                    placeholder="Search or enter product name"
                    fullWidth
                  />
                )}
              />

              {/* QUANTITY */}

              <TextField
                label="Quantity"
                type="number"
                value={item.quantity}
                slotProps={{
                  htmlInput: {
                    min: 0.01,
                    step: 0.01,
                  },
                }}
                onChange={(event) =>
                  handleItemChange(
                    item.id,
                    "quantity",
                    Number(event.target.value)
                  )
                }
                fullWidth
              />

              {/* UNIT PRICE */}

              <TextField
                label="Unit Price"
                type="number"
                value={item.unitPrice}
                slotProps={{
                  htmlInput: {
                    min: 0,
                    step: 0.01,
                  },
                }}
                onChange={(event) =>
                  handleItemChange(
                    item.id,
                    "unitPrice",
                    Number(event.target.value)
                  )
                }
                fullWidth
              />

              {/* TAX */}

              <TextField
                label="Tax Rate (%)"
                type="number"
                value={item.taxRate}
                slotProps={{
                  htmlInput: {
                    min: 0,
                    max: 100,
                    step: 0.01,
                  },
                }}
                onChange={(event) =>
                  handleItemChange(
                    item.id,
                    "taxRate",
                    Number(event.target.value)
                  )
                }
                fullWidth
              />

              {/* ACCOUNT CODE */}

              <TextField
                label="Account Code"
                value={item.accountCode}
                onChange={(event) =>
                  handleItemChange(
                    item.id,
                    "accountCode",
                    event.target.value
                  )
                }
                fullWidth
              />

              {/* ITEM TYPE */}

              <TextField
                select
                label="Item Type"
                value={item.itemType}
                onChange={(event) =>
                  handleItemTypeChange(
                    item.id,
                    event.target.value
                  )
                }
                fullWidth
              >
                <MenuItem value={1}>Product</MenuItem>
                <MenuItem value={2}>Service</MenuItem>
              </TextField>

              {/* DESCRIPTION */}

              <TextField
                label="Description"
                value={item.description}
                onChange={(event) =>
                  handleItemChange(
                    item.id,
                    "description",
                    event.target.value
                  )
                }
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
            </Box>

            {/* LINE TOTAL */}

            <Box
              sx={{
                display: "flex",
                justifyContent: "flex-end",
                mt: 2,
              }}
            >
              <Typography variant="body2" color="text.secondary">
                Subtotal: {formatCurrency(lineSubtotal, currency)}
                {" | "}
                Tax: {formatCurrency(lineTax, currency)}
                {" | "}
                <strong>
                  Total: {formatCurrency(lineTotal, currency)}
                </strong>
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
            <Typography color="text.secondary">
              Subtotal
            </Typography>

            <Typography>
              {formatCurrency(subTotal, currency)}
            </Typography>
          </Box>

          <Box
            sx={{
              display: "flex",
              justifyContent: "space-between",
              mb: 1,
            }}
          >
            <Typography color="text.secondary">
              Tax
            </Typography>

            <Typography>
              {formatCurrency(taxAmount, currency)}
            </Typography>
          </Box>

          <Divider sx={{ my: 1.5 }} />

          <Box
            sx={{
              display: "flex",
              justifyContent: "space-between",
            }}
          >
            <Typography sx={{ fontWeight: 700 }}>
              Total
            </Typography>

            <Typography variant="h6" sx={{ fontWeight: 700 }}>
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

      <TextField
        label="Notes"
        value={notes}
        onChange={(event) => setNotes(event.target.value)}
        multiline
        rows={3}
        fullWidth
        placeholder="Add any additional notes for this invoice..."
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
          disabled={createInvoiceMutation.isPending}
        >
          Cancel
        </Button>

        {mode === "create" && (
          <Button
            variant="outlined"
            onClick={() => handleSubmit("new")}
            disabled={createInvoiceMutation.isPending}
          >
            Save & New
          </Button>
        )}

        <Button
          variant="contained"
          onClick={() => handleSubmit("list")}
          disabled={
            createInvoiceMutation.isPending || mode === "edit"
          }
        >
          {createInvoiceMutation.isPending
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
