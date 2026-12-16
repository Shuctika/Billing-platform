
import { Navigate, useNavigate, useParams } from "react-router-dom";

import InvoiceForm from "../components/InvoiceForm";

const CreateInvoicePage = () => {
  const { companyId } = useParams<{ companyId: string }>();
  const navigate = useNavigate();

  if (!companyId) {
    return <Navigate to="/companies" replace />;
  }

  const invoicesPath = `/companies/${companyId}/sales/invoices`;

  return (
    <InvoiceForm
      mode="create"
      invoiceId={null}
      companyId={companyId}
      onCancel={() => navigate(invoicesPath)}
      onSuccess={() => navigate(invoicesPath)}
    />
  );
};

export default CreateInvoicePage;
