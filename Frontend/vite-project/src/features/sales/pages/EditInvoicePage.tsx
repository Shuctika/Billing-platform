
import { Navigate, useNavigate, useParams } from "react-router-dom";

import InvoiceForm from "../components/InvoiceForm";

const EditInvoicePage = () => {
  const { companyId, invoiceId } = useParams<{
    companyId: string;
    invoiceId: string;
  }>();

  const navigate = useNavigate();

  if (!companyId || !invoiceId) {
    return <Navigate to="/companies" replace />;
  }

  const invoicesPath = `/companies/${companyId}/sales/invoices`;

  return (
    <InvoiceForm
      mode="edit"
      invoiceId={invoiceId}
      companyId={companyId}
      onCancel={() => navigate(invoicesPath)}
      onSuccess={() => navigate(invoicesPath)}
    />
  );
};

export default EditInvoicePage;
