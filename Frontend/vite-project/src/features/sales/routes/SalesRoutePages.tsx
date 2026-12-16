
import { useParams } from "react-router-dom";

import Invoices from "../components/Invoices";
import Receipts from "../components/Receipts";
import Products from "../components/Products";
import Payments from "../../companies/pages/Payments";

export const InvoiceListRoute = () => {
  const { companyId } = useParams<{ companyId: string }>();

  if (!companyId) return null;

  return <Invoices companyId={companyId} />;
};

export const ReceiptListRoute = () => {
  const { companyId } = useParams<{ companyId: string }>();

  if (!companyId) return null;

  return <Receipts companyId={companyId} />;
};

export const ProductsRoute = () => {
  const { companyId } = useParams<{ companyId: string }>();

  if (!companyId) return null;

  return <Products companyId={companyId} />;
};

export const PaymentsRoute = () => {
  const { companyId } = useParams<{ companyId: string }>();

  if (!companyId) return null;

  return <Payments companyId={companyId} />;
};
