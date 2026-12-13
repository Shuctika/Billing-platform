import { Routes, Route } from "react-router-dom";

import AppLayout from "../components/layout/AppLayout";
import SalesPage from "../features/sales/pages/SalesPage";
import CompaniesPage from "../features/companies/pages/CompaniesPage";

// Temporary placeholders
const Dashboard = () => <h1>Dashboard</h1>;
const Companies = () => <h1>Companies</h1>;
const Customers = () => <h1>Customers</h1>;
const PublicInvoice = () => <h1>Public Invoice</h1>;
const NotFound = () => <h1>Page Not Found</h1>;

const AppRoutes = () => {
  return (
    <Routes>
      {/* Internal application layout */}
      <Route element={<AppLayout />}>
        <Route path="/" element={<Dashboard />} />

        <Route path="/companies" element={<CompaniesPage />} />

        <Route
          path="/companies/:companyId/customers"
          element={<Customers />}
        />

        <Route
          path="/companies/:companyId/sales"
          element={<SalesPage />}
        />
      </Route>

      {/* Public invoice page - without dashboard layout */}
      <Route
        path="/public/invoice/:token"
        element={<PublicInvoice />}
      />

      <Route path="*" element={<NotFound />} />
    </Routes>
  );
};

export default AppRoutes;