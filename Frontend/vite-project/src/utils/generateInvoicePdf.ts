
import { jsPDF } from "jspdf";
import autoTable from "jspdf-autotable";

import type { Invoice } from "../features/sales/types/invoiceTypes";

const formatCurrency = (amount: number, currency: string) => {
  return new Intl.NumberFormat("en-IN", {
    style: "currency",
    currency,
    maximumFractionDigits: 2,
  }).format(amount);
};

const formatDate = (date: string) => {
  return new Date(date).toLocaleDateString("en-IN", {
    day: "2-digit",
    month: "short",
    year: "numeric",
  });
};

export const generateInvoicePdf = (invoice: Invoice) => {
  const doc = new jsPDF();

  const pageWidth = doc.internal.pageSize.getWidth();
  const margin = 14;

  const currency = invoice.currency || "INR";

  // Company heading
  doc.setFont("helvetica", "bold");
  doc.setFontSize(20);
  doc.text(invoice.sellerName, margin, 20);

  doc.setFont("helvetica", "normal");
  doc.setFontSize(9);

  const sellerAddress = doc.splitTextToSize(
    invoice.sellerAddress || "",
    90
  );

  doc.text(sellerAddress, margin, 27);

  let sellerY = 27 + sellerAddress.length * 4;

  if (invoice.sellerGstNumber) {
    doc.text(
      `GSTIN: ${invoice.sellerGstNumber}`,
      margin,
      sellerY + 2
    );
  }

  // Invoice heading
  doc.setFont("helvetica", "bold");
  doc.setFontSize(22);

  doc.text("INVOICE", pageWidth - margin, 20, {
    align: "right",
  });

  doc.setFontSize(10);
  doc.setFont("helvetica", "bold");

  doc.text(
    invoice.invoiceNumber || "Invoice",
    pageWidth - margin,
    28,
    { align: "right" }
  );

  doc.setFont("helvetica", "normal");
  doc.setFontSize(9);

  doc.text(
    `Status: ${invoice.invoiceStatus}`,
    pageWidth - margin,
    35,
    { align: "right" }
  );

  doc.text(
    `Invoice Date: ${formatDate(invoice.purchaseDate)}`,
    pageWidth - margin,
    42,
    { align: "right" }
  );

  doc.text(
    `Due Date: ${formatDate(invoice.dueDate)}`,
    pageWidth - margin,
    49,
    { align: "right" }
  );

  // Customer details
  const customerY = Math.max(sellerY + 15, 65);

  doc.setFont("helvetica", "bold");
  doc.setFontSize(10);
  doc.text("BILL TO", margin, customerY);

  doc.setFont("helvetica", "bold");
  doc.setFontSize(11);
  doc.text(invoice.customerName, margin, customerY + 7);

  doc.setFont("helvetica", "normal");
  doc.setFontSize(9);

  const billingAddress = doc.splitTextToSize(
    invoice.billingAddress || "",
    85
  );

  doc.text(billingAddress, margin, customerY + 13);

  if (invoice.customerGstNumber) {
    doc.text(
      `GSTIN: ${invoice.customerGstNumber}`,
      margin,
      customerY + 13 + billingAddress.length * 4
    );
  }

  // Invoice items
  const tableStartY = customerY + 35;

  const tableRows = invoice.items.map((item) => [
    item.itemName,
    [
      item.description,
      item.accountCode ? `Code: ${item.accountCode}` : "",
    ]
      .filter(Boolean)
      .join("\n"),
    item.quantity.toString(),
    formatCurrency(item.unitPrice, currency),
    `${item.taxRate}%`,
    formatCurrency(item.totalAmount, currency),
  ]);

  autoTable(doc, {
    startY: tableStartY,
    head: [[
      "Item",
      "Description",
      "Qty",
      "Rate",
      "Tax",
      "Amount",
    ]],
    body: tableRows,
    theme: "grid",
    styles: {
      font: "helvetica",
      fontSize: 8,
      cellPadding: 3,
      overflow: "linebreak",
    },
    headStyles: {
      fillColor: [36, 75, 135],
      textColor: 255,
      fontStyle: "bold",
    },
    columnStyles: {
      0: { cellWidth: 37 },
      1: { cellWidth: 48 },
      2: { cellWidth: 13, halign: "right" },
      3: { cellWidth: 28, halign: "right" },
      4: { cellWidth: 17, halign: "right" },
      5: { cellWidth: 35, halign: "right" },
    },
    margin: {
      left: margin,
      right: margin,
    },
  });

  // Totals
  const finalY =
    (doc as any).lastAutoTable.finalY + 12;

  const totalsX = pageWidth - margin;
  const labelX = totalsX - 65;
  let currentY = finalY;

  const addTotalRow = (
    label: string,
    amount: number,
    bold = false
  ) => {
    doc.setFont(
      "helvetica",
      bold ? "bold" : "normal"
    );
    doc.setFontSize(bold ? 11 : 9);

    doc.text(label, labelX, currentY);
    doc.text(
      formatCurrency(amount, currency),
      totalsX,
      currentY,
      { align: "right" }
    );

    currentY += 7;
  };

  addTotalRow("Subtotal", invoice.subTotal);
  addTotalRow("Tax Amount", invoice.taxAmount);

  doc.setDrawColor(200, 200, 200);
  doc.line(labelX, currentY - 3, totalsX, currentY - 3);

  addTotalRow("Grand Total", invoice.totalAmount, true);
  addTotalRow("Amount Paid", invoice.paidAmount);
  addTotalRow("Outstanding", invoice.outstandingAmount, true);

  // Notes
  if (invoice.notes?.trim()) {
    currentY += 8;

    doc.setFont("helvetica", "bold");
    doc.setFontSize(10);
    doc.text("Notes", margin, currentY);

    currentY += 6;

    doc.setFont("helvetica", "normal");
    doc.setFontSize(9);

    const notes = doc.splitTextToSize(
      invoice.notes,
      pageWidth - margin * 2
    );

    doc.text(notes, margin, currentY);
  }

  // Page numbers
  const pageCount = doc.internal.pages.length - 1;

  for (let page = 1; page <= pageCount; page++) {
    doc.setPage(page);

    doc.setFont("helvetica", "normal");
    doc.setFontSize(8);
    doc.setTextColor(120);

    doc.text(
      `Page ${page} of ${pageCount}`,
      pageWidth / 2,
      doc.internal.pageSize.getHeight() - 8,
      { align: "center" }
    );
  }

  // Download PDF
  const fileName = (
    invoice.invoiceNumber || `Invoice-${invoice.id}`
  ).replace(/[^a-zA-Z0-9_-]/g, "_");

  doc.save(`${fileName}.pdf`);
};
