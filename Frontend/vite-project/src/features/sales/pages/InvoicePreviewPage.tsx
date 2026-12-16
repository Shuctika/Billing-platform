
import { Navigate, useNavigate, useParams } from "react-router-dom";
import { useQuery } from "@tanstack/react-query";

import {
  Alert,
  Avatar,
  Box,
  Button,
  Chip,
  CircularProgress,
  Divider,
  IconButton,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableRow,
  Tooltip,
  Typography,
} from "@mui/material";

import ArrowBackRoundedIcon from "@mui/icons-material/ArrowBackRounded";
import DownloadRoundedIcon from "@mui/icons-material/DownloadRounded";
import DescriptionRoundedIcon from "@mui/icons-material/DescriptionRounded";

import { getInvoiceById } from "../api/invoiceApi";
import { generateInvoicePdf } from "../../../utils/generateInvoicePdf";
import type { Invoice } from "../types/invoiceTypes";

const formatCurrency = (amount: number, currency: string) =>
  new Intl.NumberFormat("en-IN", {
    style: "currency",
    currency,
    maximumFractionDigits: 2,
  }).format(amount);

const formatDate = (date: string) =>
  new Date(date).toLocaleDateString("en-IN", {
    day: "2-digit",
    month: "short",
    year: "numeric",
  });

const InvoicePreviewPage = () => {
  const { companyId, invoiceId } = useParams<{
    companyId: string;
    invoiceId: string;
  }>();

  const navigate = useNavigate();

  if (!companyId || !invoiceId) {
    return <Navigate to="/companies" replace />;
  }

  const invoicesPath = `/companies/${companyId}/sales/invoices`;

  const {
    data: invoice,
    isLoading,
    isError,
  } = useQuery({
    queryKey: ["invoice", companyId, invoiceId],
    queryFn: () => getInvoiceById(companyId, invoiceId),
    enabled: Boolean(companyId && invoiceId),
  });

  const handleDownloadPdf = (invoice: Invoice) => {
    generateInvoicePdf(invoice);
  };

  if (isLoading) {
    return (
      <Box
        sx={{
          display: "flex",
          justifyContent: "center",
          alignItems: "center",
          py: 8,
        }}
      >
        <CircularProgress />
      </Box>
    );
  }

  if (isError || !invoice) {
    return (
      <Box sx={{ py: 4 }}>
        <Alert severity="error">
          Failed to load invoice. Please try again.
        </Alert>

        <Button
          startIcon={<ArrowBackRoundedIcon />}
          onClick={() => navigate(invoicesPath)}
          sx={{ mt: 2 }}
        >
          Back to invoices
        </Button>
      </Box>
    );
  }

  const canDownload =
    invoice.invoiceStatus.toLowerCase() !== "draft";

  return (
    <Box>
      {/* Page Header */}
      <Box
        sx={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: "center",
          mb: 3,
          gap: 2,
        }}
      >
        <Box>
          <Button
            startIcon={<ArrowBackRoundedIcon />}
            onClick={() => navigate(invoicesPath)}
            sx={{ mb: 1 }}
          >
            Back to invoices
          </Button>

          <Typography
            variant="h5"
            sx={{ fontWeight: 700, color: "#172B4D" }}
          >
            Invoice Preview
          </Typography>

          <Typography
            variant="body2"
            color="text.secondary"
            sx={{ mt: 0.5 }}
          >
            View invoice details and download the PDF.
          </Typography>
        </Box>

        <Chip
          label={invoice.invoiceStatus}
          color={
            invoice.invoiceStatus.toLowerCase() === "issued"
              ? "success"
              : "default"
          }
        />
      </Box>

      {/* Invoice Document */}
      <Paper
        elevation={0}
        sx={{
          maxWidth: 1000,
          mx: "auto",
          p: { xs: 2, sm: 4, md: 5 },
          border: "1px solid #E8ECF2",
          borderRadius: 2.5,
        }}
      >
        {/* Seller and Invoice Details */}
        <Box
          sx={{
            display: "flex",
            justifyContent: "space-between",
            gap: 3,
            flexWrap: "wrap",
          }}
        >
          <Box sx={{ maxWidth: 400 }}>
            <Typography
              variant="h5"
              sx={{ fontWeight: 800, color: "#172B4D" }}
            >
              {invoice.sellerName}
            </Typography>

            <Typography
              variant="body2"
              color="text.secondary"
              sx={{ mt: 1, whiteSpace: "pre-line" }}
            >
              {invoice.sellerAddress}
            </Typography>

            {invoice.sellerGstNumber && (
              <Typography variant="body2" sx={{ mt: 1 }}>
                <strong>GSTIN:</strong> {invoice.sellerGstNumber}
              </Typography>
            )}
          </Box>

          <Box sx={{ textAlign: { xs: "left", sm: "right" } }}>
            <Typography
              variant="h3"
              sx={{
                fontWeight: 800,
                color: "#244B87",
                letterSpacing: 1,
              }}
            >
              INVOICE
            </Typography>

            <Typography
              sx={{ fontWeight: 700, mt: 1, color: "#172B4D" }}
            >
              {invoice.invoiceNumber || "Draft Invoice"}
            </Typography>

            <Typography variant="body2" color="text.secondary" sx={{ mt: 1 }}>
              Invoice Date: {formatDate(invoice.purchaseDate)}
            </Typography>

            <Typography variant="body2" color="text.secondary">
              Due Date: {formatDate(invoice.dueDate)}
            </Typography>
          </Box>
        </Box>

        <Divider sx={{ my: 4 }} />

        {/* Customer Details */}
        <Box sx={{ mb: 4 }}>
          <Typography
            variant="overline"
            sx={{ fontWeight: 700, color: "#667085" }}
          >
            BILL TO
          </Typography>

          <Typography
            variant="h6"
            sx={{ fontWeight: 700, color: "#172B4D", mt: 0.5 }}
          >
            {invoice.customerName}
          </Typography>

          <Typography
            variant="body2"
            color="text.secondary"
            sx={{ mt: 0.5, whiteSpace: "pre-line" }}
          >
            {invoice.billingAddress}
          </Typography>

          {invoice.customerGstNumber && (
            <Typography variant="body2" sx={{ mt: 1 }}>
              <strong>GSTIN:</strong> {invoice.customerGstNumber}
            </Typography>
          )}
        </Box>

        {/* Items Table */}
        <Table>
          <TableHead>
            <TableRow sx={{ bgcolor: "#F8FAFC" }}>
              {[
                "Item",
                "Description",
                "Qty",
                "Rate",
                "Tax",
                "Amount",
              ].map((heading) => (
                <TableCell
                  key={heading}
                  sx={{
                    fontWeight: 700,
                    fontSize: 12,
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
            {invoice.items.map((item) => (
              <TableRow key={item.id}>
                <TableCell sx={{ fontWeight: 600 }}>
                  {item.itemName}
                </TableCell>

                <TableCell>
                  <Typography variant="body2">
                    {item.description || "-"}
                  </Typography>

                  {item.accountCode && (
                    <Typography
                      variant="caption"
                      color="text.secondary"
                    >
                      Code: {item.accountCode}
                    </Typography>
                  )}
                </TableCell>

                <TableCell>{item.quantity}</TableCell>

                <TableCell sx={{ whiteSpace: "nowrap" }}>
                  {formatCurrency(item.unitPrice, invoice.currency)}
                </TableCell>

                <TableCell>{item.taxRate}%</TableCell>

                <TableCell sx={{ fontWeight: 600, whiteSpace: "nowrap" }}>
                  {formatCurrency(item.totalAmount, invoice.currency)}
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>

        {/* Totals */}
        <Box
          sx={{
            display: "flex",
            justifyContent: "flex-end",
            mt: 4,
          }}
        >
          <Box sx={{ width: { xs: "100%", sm: 330 } }}>
            {[
              ["Subtotal", invoice.subTotal],
              ["Tax Amount", invoice.taxAmount],
              ["Grand Total", invoice.totalAmount],
              ["Amount Paid", invoice.paidAmount],
              ["Outstanding", invoice.outstandingAmount],
            ].map(([label, amount], index) => (
              <Box
                key={label}
                sx={{
                  display: "flex",
                  justifyContent: "space-between",
                  py: 1,
                  borderBottom:
                    index === 1 ? "1px solid #D0D5DD" : "none",
                }}
              >
                <Typography
                  sx={{
                    fontWeight: index === 2 || index === 4 ? 700 : 400,
                    color: "#344054",
                  }}
                >
                  {label}
                </Typography>

                <Typography
                  sx={{
                    fontWeight: index === 2 || index === 4 ? 700 : 500,
                    color: "#172B4D",
                  }}
                >
                  {formatCurrency(Number(amount), invoice.currency)}
                </Typography>
              </Box>
            ))}
          </Box>
        </Box>

        {/* Notes */}
        {invoice.notes?.trim() && (
          <Box sx={{ mt: 4 }}>
            <Typography sx={{ fontWeight: 700, mb: 1 }}>
              Notes
            </Typography>

            <Typography
              variant="body2"
              color="text.secondary"
              sx={{ whiteSpace: "pre-line" }}
            >
              {invoice.notes}
            </Typography>
          </Box>
        )}

        <Divider sx={{ mt: 5, mb: 3 }} />

        {/* Bottom Download Action */}
        <Box
          sx={{
            display: "flex",
            justifyContent: "space-between",
            alignItems: "center",
            gap: 2,
            flexWrap: "wrap",
          }}
        >
          <Box>
            <Typography sx={{ fontWeight: 700, color: "#172B4D" }}>
              Invoice Document
            </Typography>

            <Typography variant="caption" color="text.secondary">
              Download a copy of this invoice as a PDF.
            </Typography>
          </Box>

          {canDownload && (
            <Button
              variant="contained"
              startIcon={<DownloadRoundedIcon />}
              onClick={() => handleDownloadPdf(invoice)}
            >
              Download PDF
            </Button>
          )}
        </Box>
      </Paper>
    </Box>
  );
};

export default InvoicePreviewPage;
