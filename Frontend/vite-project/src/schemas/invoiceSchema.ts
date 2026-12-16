import { z } from "zod";

// -----------------------------
// New Customer Validation
// -----------------------------

export const newCustomerSchema = z.object({
  name: z.string().trim().min(1, "Customer name is required"),

  email: z
    .string()
    .trim()
    .refine(
      (value) =>
        value === "" ||
        z.string().email().safeParse(value).success,
      "Enter a valid email address"
    ),

  phone: z.string(),

  gstNumber: z.string(),

  billingAddress: z
    .string()
    .trim()
    .min(1, "Billing address is required"),
});

// -----------------------------
// Invoice Item Validation
// -----------------------------

export const invoiceItemSchema = z.object({
  invoiceItemId: z.string(),

  productId: z.string().nullable(),

  itemName: z
    .string()
    .trim()
    .min(1, "Product or service name is required"),

  itemType: z.union([
  z.literal(1),
  z.literal(2),
]),

  description: z.string(),

  accountCode: z
    .string()
    .trim()
    .min(1, "Account code is required"),

  quantity: z
    .number()
    .finite("Enter a valid quantity")
    .positive("Quantity must be greater than zero"),

  unitPrice: z
    .number()
    .finite("Enter a valid price")
    .min(0, "Price cannot be negative"),

  taxRate: z
    .number()
    .finite("Enter a valid tax rate")
    .min(0, "Tax cannot be negative")
    .max(100, "Tax cannot exceed 100%"),
});

// -----------------------------
// Invoice Validation
// -----------------------------

export const invoiceSchema = z
  .object({
    customerId: z.string(),

    isNewCustomer: z.boolean(),

    newCustomer: newCustomerSchema,

    purchaseDate: z
      .string()
      .min(1, "Invoice date is required"),

    dueDate: z
      .string()
      .min(1, "Due date is required"),

    currency: z.enum(["INR", "USD", "GBP", "EUR"]),

    notes: z.string(),

    items: z
      .array(invoiceItemSchema)
      .min(1, "Please add at least one invoice item"),
  })
  .superRefine((data, ctx) => {
    if (!data.isNewCustomer && !data.customerId) {
      ctx.addIssue({
        code: "custom",
        path: ["customerId"],
        message: "Select a customer",
      });
    }

    if (data.isNewCustomer) {
      const result = newCustomerSchema.safeParse(data.newCustomer);

      if (!result.success) {
        result.error.issues.forEach((issue) => {
          ctx.addIssue({
            ...issue,
            path: ["newCustomer", ...issue.path],
          });
        });
      }
    }
  });

// -----------------------------
// TypeScript Types
// -----------------------------

export type NewCustomerFormValues = z.infer<
  typeof newCustomerSchema
>;

export type InvoiceFormValues = z.infer<
  typeof invoiceSchema
>;

export type InvoiceItemFormValues = z.infer<
  typeof invoiceItemSchema
>;
