import { Routes, Route, Navigate } from "react-router-dom";

import AppLayout from "../components/layout/AppLayout";
import CompaniesPage from "../features/companies/pages/CompaniesPage";
import InvoicePreviewPage from "../features/sales/pages/InvoicePreviewPage";
import SalesPage from "../features/sales/pages/SalesPage";
import CreateInvoicePage from "../features/sales/pages/CreateInvoicePage";
import EditInvoicePage from "../features/sales/pages/EditInvoicePage";

import {
  InvoiceListRoute,
  ReceiptListRoute,
  ProductsRoute,
  PaymentsRoute,
} from "../features/sales/routes/SalesRoutePages";
import CompanyPage from "../features/companies/pages/CompanyPage";
import CompanyProfilePage from "../features/companies/pages/CompanyProfilePage";

const Dashboard = () => <h1>Dashboard</h1>;
const Customers = () => <h1>Customers</h1>;
const PublicInvoice = () => <h1>Public Invoice</h1>;
const NotFound = () => <h1>Page Not Found</h1>;

const AppRoutes = () => {
  return (
    <Routes>
      {/* Main application layout */}
      <Route element={<AppLayout />}>
        <Route path="/" element={<Dashboard />} />

        <Route path="/companies" element={<CompaniesPage />} />

        <Route path="/companies/:companyId" element={<CompanyPage />}>
          <Route index element={<Navigate to="profile" replace />} />

          <Route path="profile" element={<CompanyProfilePage />} />

          <Route path="sales" element={<SalesPage />}>
            <Route index element={<Navigate to="invoices" replace />} />

            <Route path="invoices" element={<InvoiceListRoute />} />
            <Route path="invoices/new" element={<CreateInvoicePage />} />
            <Route
              path="invoices/:invoiceId"
              element={<InvoicePreviewPage />}
            />
            <Route
              path="invoices/:invoiceId/edit"
              element={<EditInvoicePage />}
            />

            <Route path="receipts" element={<ReceiptListRoute />} />
            <Route path="products" element={<ProductsRoute />} />
            <Route path="payments" element={<PaymentsRoute />} />
          </Route>
        </Route>
      </Route>

      {/* Public invoice - outside application layout */}
      <Route path="/public/invoice/:token" element={<PublicInvoice />} />

      <Route path="*" element={<NotFound />} />
    </Routes>
  );
};

export default AppRoutes;
