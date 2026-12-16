import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { generateInvoicePdf } from "../../../utils/generateInvoicePdf";
import DownloadRoundedIcon from "@mui/icons-material/DownloadRounded";
import {
  Alert,
  Box,
  Button,
  Chip,
  CircularProgress,
  Dialog,
  DialogActions,
  DialogContent,
  DialogContentText,
  DialogTitle,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Typography,
  Avatar,
  IconButton,
  Tooltip,
} from "@mui/material";

import DescriptionRoundedIcon from "@mui/icons-material/DescriptionRounded";

import { issueInvoice } from "../api/invoiceApi";
import { useInvoices } from "../hooks/useInvoices";
import type { Invoice } from "../types/invoiceTypes";

interface Props {
  companyId: string;
}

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

const getInvoiceStatusColor = (
  status: string,
): "success" | "warning" | "default" => {
  switch (status.toLowerCase()) {
    case "issued":
      return "success";
    case "draft":
      return "warning";
    default:
      return "default";
  }
};

const getPaymentStatusColor = (
  status: string,
): "success" | "warning" | "error" | "default" => {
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
  const navigate = useNavigate();
  const queryClient = useQueryClient();

  const { data: invoices = [], isLoading, isError } = useInvoices(companyId);

  const [selectedInvoice, setSelectedInvoice] = useState<Invoice | null>(null);

  const basePath = `/companies/${companyId}/sales/invoices`;

  // Issue invoice mutation
  const issueMutation = useMutation({
    mutationFn: ({
      invoiceId,
      version,
    }: {
      invoiceId: string;
      version: number;
    }) => issueInvoice(companyId, invoiceId, version),

    onSuccess: async () => {
      setSelectedInvoice(null);

      await queryClient.invalidateQueries({
        queryKey: ["invoices", companyId],
      });
    },
  });

  // Dashboard calculations
  const totalInvoices = invoices.length;

  const totalOutstanding = invoices
    .filter((invoice) => invoice.invoiceStatus.toLowerCase() === "issued")
    .reduce((total, invoice) => total + invoice.outstandingAmount, 0);

  const totalPaid = invoices.reduce(
    (total, invoice) => total + invoice.paidAmount,
    0,
  );

  // Navigation handlers
  const handleCreate = () => {
    navigate(`${basePath}/new`);
  };

  const handleEdit = (invoiceId: string) => {
    navigate(`${basePath}/${invoiceId}/edit`);
  };

  const handleView = (invoiceId: string) => {
    window.open(`${basePath}/${invoiceId}`, "_blank", "noopener,noreferrer");
  };

  // Issue handlers
  const handleIssueClick = (invoice: Invoice) => {
    issueMutation.reset();
    setSelectedInvoice(invoice);
  };
  const handleDownloadPdf = (invoice: Invoice) => {
    generateInvoicePdf(invoice);
  };
  const handleConfirmIssue = () => {
    if (!selectedInvoice) return;

    issueMutation.mutate({
      invoiceId: selectedInvoice.id,
      version: selectedInvoice.version,
    });
  };

  const handleCloseIssueDialog = () => {
    if (issueMutation.isPending) return;

    setSelectedInvoice(null);
    issueMutation.reset();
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
      {/* Dashboard */}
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

      {/* Invoice List */}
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
              sx={{
                fontWeight: 700,
                color: "#172B4D",
                fontSize: 15,
              }}
            >
              All Invoices
            </Typography>

            <Typography
              sx={{
                color: "text.secondary",
                fontSize: 12,
                mt: 0.3,
              }}
            >
              View and manage your company invoices.
            </Typography>
          </Box>

          <Box
            sx={{
              display: "flex",
              alignItems: "center",
              gap: 1,
            }}
          >
            <Chip
              label={`${totalInvoices} invoices`}
              size="small"
              sx={{
                bgcolor: "#EEF4FF",
                color: "#244B87",
                fontWeight: 600,
              }}
            />

            <Button variant="contained" onClick={handleCreate}>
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
                const isDraft = invoice.invoiceStatus.toLowerCase() === "draft";

                const canEdit = isDraft && invoice.paidAmount === 0;

                return (
                  <TableRow
                    key={invoice.id}
                    hover
                    sx={{
                      "&:last-child td": {
                        borderBottom: 0,
                      },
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
                          sx={{
                            color: "#244B87",
                            fontSize: 20,
                          }}
                        />

                        <Typography
                          sx={{
                            fontWeight: 600,
                            fontSize: 13,
                            color: "#172B4D",
                          }}
                        >
                          {invoice.invoiceNumber || "Draft"}
                        </Typography>
                      </Box>
                    </TableCell>

                    <TableCell sx={{ fontSize: 13 }}>
                      {invoice.customerName}
                    </TableCell>

                    <TableCell
                      sx={{
                        fontSize: 13,
                        whiteSpace: "nowrap",
                      }}
                    >
                      {formatDate(invoice.purchaseDate)}
                    </TableCell>

                    <TableCell
                      sx={{
                        fontSize: 13,
                        whiteSpace: "nowrap",
                      }}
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
                      {formatCurrency(invoice.totalAmount, invoice.currency)}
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
                        invoice.currency,
                      )}
                    </TableCell>

                    <TableCell>
                      <Chip
                        label={invoice.invoiceStatus}
                        size="small"
                        color={getInvoiceStatusColor(invoice.invoiceStatus)}
                        sx={{
                          fontSize: 11,
                          fontWeight: 600,
                        }}
                      />
                    </TableCell>

                    <TableCell>
                      <Chip
                        label={invoice.paymentStatus}
                        size="small"
                        color={getPaymentStatusColor(invoice.paymentStatus)}
                        sx={{
                          fontSize: 11,
                          fontWeight: 600,
                        }}
                      />
                    </TableCell>

                    {/* Actions */}
                    <TableCell>
                      <Box
                        sx={{
                          display: "flex",
                          alignItems: "center",
                          gap: 1,
                        }}
                      >
                        {canEdit ? (
                          <>
                            <Button
                              size="small"
                              variant="outlined"
                              onClick={() => handleEdit(invoice.id)}
                            >
                              Edit
                            </Button>

                            <Button
                              size="small"
                              variant="contained"
                              onClick={() => handleIssueClick(invoice)}
                            >
                              Issue
                            </Button>
                          </>
                        ) : (
                          <>
                            <Button
                              size="small"
                              onClick={() => handleView(invoice.id)}
                            >
                              View
                            </Button>

                            {invoice.invoiceStatus.toLowerCase() ===
                              "issued" && (
                              <Tooltip title="Download PDF">
                                <IconButton
                                  size="small"
                                  onClick={() => handleDownloadPdf(invoice)}
                                  sx={{
                                    bgcolor: "#EEF4FF",
                                    color: "#244B87",
                                    "&:hover": {
                                      bgcolor: "#DCE8FF",
                                    },
                                  }}
                                >
                                  <Avatar
                                    sx={{
                                      width: 28,
                                      height: 28,
                                      bgcolor: "transparent",
                                      color: "inherit",
                                    }}
                                  >
                                    <DownloadRoundedIcon fontSize="small" />
                                  </Avatar>
                                </IconButton>
                              </Tooltip>
                            )}
                          </>
                        )}
                      </Box>
                    </TableCell>
                  </TableRow>
                );
              })}

              {invoices.length === 0 && (
                <TableRow>
                  <TableCell colSpan={9} align="center" sx={{ py: 6 }}>
                    <DescriptionRoundedIcon
                      sx={{
                        fontSize: 38,
                        color: "#98A2B3",
                        mb: 1,
                      }}
                    />

                    <Typography
                      sx={{
                        fontWeight: 600,
                        color: "#344054",
                      }}
                    >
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

      {/* Issue Confirmation Dialog */}
      <Dialog
        open={Boolean(selectedInvoice)}
        onClose={handleCloseIssueDialog}
        maxWidth="xs"
        fullWidth
      >
        <DialogTitle sx={{ fontWeight: 700 }}>Issue Invoice?</DialogTitle>

        <DialogContent>
          <DialogContentText>
            Are you sure you want to issue this invoice to{" "}
            <strong>{selectedInvoice?.customerName}</strong>?
            <br />
            <br />
            Once issued, the invoice will receive its official invoice number
            and cannot be edited as a draft.
          </DialogContentText>

          {issueMutation.isError && (
            <Alert severity="error" sx={{ mt: 2 }}>
              {issueMutation.error instanceof Error
                ? issueMutation.error.message
                : "Failed to issue invoice. Please try again."}
            </Alert>
          )}
        </DialogContent>

        <DialogActions sx={{ p: 2 }}>
          <Button
            onClick={handleCloseIssueDialog}
            disabled={issueMutation.isPending}
            color="inherit"
          >
            Cancel
          </Button>

          <Button
            variant="contained"
            onClick={handleConfirmIssue}
            disabled={issueMutation.isPending}
          >
            {issueMutation.isPending ? (
              <CircularProgress size={20} color="inherit" />
            ) : (
              "Confirm Issue"
            )}
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
};

export default Invoices;
