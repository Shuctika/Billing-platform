
import {
  Box,
  Button,
  Chip,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Typography,
} from "@mui/material";

import DescriptionRoundedIcon from "@mui/icons-material/DescriptionRounded";
import { useState } from "react";

import { useInvoices } from "../hooks/useInvoices";
import InvoiceForm from "../components/InvoiceForm";

interface Props {
  companyId: string;
}

type InvoicePageMode = "list" | "create" | "edit";

const formatCurrency = (amount: number, currency: string) =>
  new Intl.NumberFormat("en-GB", {
    style: "currency",
    currency,
  }).format(amount);

const formatDate = (date: string) =>
  new Date(date).toLocaleDateString("en-GB", {
    day: "2-digit",
    month: "short",
    year: "numeric",
  });

const getInvoiceStatusColor = (status: string) => {
  switch (status.toLowerCase()) {
    case "issued":
      return "success";
    case "draft":
      return "warning";
    case "cancelled":
      return "default";
    default:
      return "default";
  }
};

const getPaymentStatusColor = (status: string) => {
  switch (status.toLowerCase()) {
    case "paid":
      return "success";
    case "partiallypaid":
      return "warning";
    case "unpaid":
      return "error";
    default:
      return "default";
  }
};

const Invoices = ({ companyId }: Props) => {
  const {
    data: invoices = [],
    isLoading,
    isError,
  } = useInvoices(companyId);

  const [pageMode, setPageMode] = useState<InvoicePageMode>("list");

  const [selectedInvoiceId, setSelectedInvoiceId] = useState<string | null>(
    null
  );

  // Dashboard calculations

  const totalInvoices = invoices.length;

  const totalOutstanding = invoices
    .filter((invoice) => invoice.invoiceStatus === "Issued")
    .reduce((total, invoice) => total + invoice.outstandingAmount, 0);

  const totalPaid = invoices.reduce(
    (total, invoice) => total + invoice.paidAmount,
    0
  );

  // Page actions

  const handleCreate = () => {
    setSelectedInvoiceId(null);
    setPageMode("create");
  };

  const handleEdit = (invoiceId: string) => {
    setSelectedInvoiceId(invoiceId);
    setPageMode("edit");
  };

  const handleCancel = () => {
    setSelectedInvoiceId(null);
    setPageMode("list");
  };

  const handleSuccess = () => {
    setSelectedInvoiceId(null);
    setPageMode("list");
  };

  if (isLoading) {
    return (
      <Typography sx={{ color: "text.secondary", py: 3 }}>
        Loading invoices...
      </Typography>
    );
  }

  if (isError) {
    return (
      <Typography sx={{ color: "error.main", py: 3 }}>
        Failed to load invoices. Please try again.
      </Typography>
    );
  }

  return (
    <Box>

      {/* 1. Dashboard - List and Edit modes */}

      {pageMode !== "create" && (
        <Box
          sx={{
            display: "grid",
            gridTemplateColumns: {
              xs: "1fr",
              sm: "repeat(3, 1fr)",
            },
            gap: 2,
            mb: 3,
          }}
        >
          {[
            {
              label: "Total Invoices",
              value: totalInvoices,
            },
            {
              label: "Total Collected",
              value: totalPaid,
              currency: true,
            },
            {
              label: "Outstanding Amount",
              value: totalOutstanding,
              currency: true,
            },
          ].map((item) => (
            <Paper
              key={item.label}
              elevation={0}
              sx={{
                p: 2.5,
                border: "1px solid #E8ECF2",
                borderRadius: 2.5,
              }}
            >
              <Typography sx={{ color: "text.secondary", fontSize: 13 }}>
                {item.label}
              </Typography>

              <Typography
                sx={{
                  mt: 1,
                  fontSize: 24,
                  fontWeight: 700,
                  color: "#172B4D",
                }}
              >
                {item.currency
                  ? formatCurrency(item.value, invoices[0]?.currency ?? "GBP")
                  : item.value}
              </Typography>
            </Paper>
          ))}
        </Box>
      )}

      {/* 2. Invoice List - List and Create modes */}

      {pageMode !== "edit" && (
        <Paper
          elevation={0}
          sx={{
            border: "1px solid #E8ECF2",
            borderRadius: 2.5,
            overflow: "hidden",
          }}
        >
          {/* Table Heading */}

          <Box
            sx={{
              px: 2.5,
              py: 2,
              display: "flex",
              alignItems: "center",
              justifyContent: "space-between",
              gap: 2,
            }}
          >
            <Box>
              <Typography
                sx={{ fontWeight: 700, color: "#172B4D", fontSize: 15 }}
              >
                All Invoices
              </Typography>

              <Typography
                sx={{ color: "text.secondary", fontSize: 12, mt: 0.3 }}
              >
                View and manage your company invoices.
              </Typography>
            </Box>

            <Box sx={{ display: "flex", alignItems: "center", gap: 1 }}>
              <Chip
                label={`${totalInvoices} invoices`}
                size="small"
                sx={{
                  bgcolor: "#EEF4FF",
                  color: "#244B87",
                  fontWeight: 600,
                }}
              />

              <Button
                variant="contained"
                onClick={handleCreate}
              >
                Create Invoice
              </Button>
            </Box>
          </Box>

          {/* Invoice Table */}

          <TableContainer>
            <Table>
              <TableHead>
                <TableRow sx={{ bgcolor: "#F8FAFC" }}>
                  {[
                    "Invoice",
                    "Customer",
                    "Invoice Date",
                    "Due Date",
                    "Total",
                    "Outstanding",
                    "Invoice Status",
                    "Payment Status",
                    "Action",
                  ].map((heading) => (
                    <TableCell
                      key={heading}
                      sx={{
                        py: 1.8,
                        fontSize: 12,
                        fontWeight: 700,
                        color: "#667085",
                        whiteSpace: "nowrap",
                      }}
                    >
                      {heading}
                    </TableCell>
                  ))}
                </TableRow>
              </TableHead>

              <TableBody>
                {invoices.map((invoice) => {
                  const canEdit =
                    invoice.invoiceStatus.toLowerCase() === "draft" &&
                    invoice.paidAmount === 0;

                  return (
                    <TableRow
                      key={invoice.id}
                      hover
                      sx={{
                        "&:last-child td": { borderBottom: 0 },
                      }}
                    >
                      <TableCell>
                        <Box
                          sx={{
                            display: "flex",
                            alignItems: "center",
                            gap: 1.2,
                          }}
                        >
                          <DescriptionRoundedIcon
                            sx={{ color: "#244B87", fontSize: 20 }}
                          />

                          <Typography
                            sx={{
                              fontWeight: 600,
                              fontSize: 13,
                              color: "#172B4D",
                            }}
                          >
                            {invoice.invoiceNumber}
                          </Typography>
                        </Box>
                      </TableCell>

                      <TableCell sx={{ fontSize: 13 }}>
                        {invoice.customerName}
                      </TableCell>

                      <TableCell
                        sx={{ fontSize: 13, whiteSpace: "nowrap" }}
                      >
                        {formatDate(invoice.purchaseDate)}
                      </TableCell>

                      <TableCell
                        sx={{ fontSize: 13, whiteSpace: "nowrap" }}
                      >
                        {formatDate(invoice.dueDate)}
                      </TableCell>

                      <TableCell
                        sx={{
                          fontSize: 13,
                          fontWeight: 600,
                          whiteSpace: "nowrap",
                        }}
                      >
                        {formatCurrency(
                          invoice.totalAmount,
                          invoice.currency
                        )}
                      </TableCell>

                      <TableCell
                        sx={{
                          fontSize: 13,
                          fontWeight: 600,
                          whiteSpace: "nowrap",
                        }}
                      >
                        {formatCurrency(
                          invoice.outstandingAmount,
                          invoice.currency
                        )}
                      </TableCell>

                      <TableCell>
                        <Chip
                          label={invoice.invoiceStatus}
                          size="small"
                          color={getInvoiceStatusColor(
                            invoice.invoiceStatus
                          )}
                          sx={{ fontSize: 11, fontWeight: 600 }}
                        />
                      </TableCell>

                      <TableCell>
                        <Chip
                          label={invoice.paymentStatus}
                          size="small"
                          color={getPaymentStatusColor(
                            invoice.paymentStatus
                          )}
                          sx={{ fontSize: 11, fontWeight: 600 }}
                        />
                      </TableCell>

                      <TableCell>
                        <Button
                          size="small"
                          disabled={!canEdit}
                          onClick={() => handleEdit(invoice.id)}
                        >
                          Edit
                        </Button>
                      </TableCell>
                    </TableRow>
                  );
                })}

                {invoices.length === 0 && (
                  <TableRow>
                    <TableCell colSpan={9} align="center" sx={{ py: 6 }}>
                      <DescriptionRoundedIcon
                        sx={{ fontSize: 38, color: "#98A2B3", mb: 1 }}
                      />

                      <Typography sx={{ fontWeight: 600, color: "#344054" }}>
                        No invoices yet
                      </Typography>

                      <Typography
                        sx={{
                          fontSize: 13,
                          color: "text.secondary",
                          mt: 0.5,
                        }}
                      >
                        Create your first invoice to get started.
                      </Typography>
                    </TableCell>
                  </TableRow>
                )}
              </TableBody>
            </Table>
          </TableContainer>
        </Paper>
      )}

      {/* 3. Create and Edit Form */}

      {pageMode !== "list" && (
        <Box sx={{ mt: pageMode === "create" ? 3 : 0 }}>
          <InvoiceForm
            mode={pageMode}
            invoiceId={selectedInvoiceId}
            companyId={companyId}
            onCancel={handleCancel}
            onSuccess={handleSuccess}
          />
        </Box>
      )}

    </Box>
  );
};

export default Invoices;
