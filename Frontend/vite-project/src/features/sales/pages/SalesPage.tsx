import { Box, Tab, Tabs, Typography } from "@mui/material";
import { useSearchParams, useParams } from "react-router-dom";

import Products from "../components/Products";
import Invoices from "../components/Invoices";
import Payments from "../components/Payments";
import Receipts from "../components/Receipts";

const tabs = ["products", "invoices", "payments", "receipts"] as const;

const SalesPage = () => {
  const [searchParams, setSearchParams] = useSearchParams();
  const { companyId } = useParams();

  const selectedTab = searchParams.get("tab") ?? "invoices";

  const activeTab = tabs.includes(selectedTab as (typeof tabs)[number])
    ? selectedTab
    : "invoices";

  const handleTabChange = (
    _event: React.SyntheticEvent,
    newValue: string
  ) => {
    setSearchParams({ tab: newValue });
  };

  const renderTabContent = () => {
    switch (activeTab) {
      case "products":
        return <Products companyId={companyId!} />;
      case "invoices":
        return <Invoices companyId={companyId!} />;
      case "payments":
        return <Payments companyId={companyId!} />;
      case "receipts":
        return <Receipts companyId={companyId!} />;
      default:
        return <Invoices companyId={companyId!} />;
    }
  };

  return (
    <Box>
      <Typography variant="h5" sx={{fontWeight:600,mb:2}}>
        Sales Management
      </Typography>

      <Tabs
        value={activeTab}
        onChange={handleTabChange}
        sx={{ borderBottom: 1, borderColor: "divider" }}
      >
        <Tab label="Products" value="products" />
        <Tab label="Invoices" value="invoices" />
        <Tab label="Payments" value="payments" />
        <Tab label="Receipts" value="receipts" />
      </Tabs>

      <Box sx={{ mt: 3 }}>
        {renderTabContent()}
      </Box>
    </Box>
  );
};

export default SalesPage;