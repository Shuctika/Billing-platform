
import { useSearchParams, useParams } from "react-router-dom";
import {
  Box,
  Paper,
  Tabs,
  Tab,
  Typography,
} from "@mui/material";

import ReceiptLongRoundedIcon from "@mui/icons-material/ReceiptLongRounded";
import PaymentsRoundedIcon from "@mui/icons-material/PaymentsRounded";
import Inventory2RoundedIcon from "@mui/icons-material/Inventory2Rounded";
import DescriptionRoundedIcon from "@mui/icons-material/DescriptionRounded";
import CreditScoreRoundedIcon from "@mui/icons-material/CreditScoreRounded";

import Products from "../components/Products";
import Invoices from "../components/Invoices";
import Payments from "../../companies/pages/Payments";
import Receipts from "../components/Receipts";

const tabs = [
  { value: "invoices", label: "Invoices", icon: <DescriptionRoundedIcon /> },
  { value: "receipts", label: "Receipts", icon: <ReceiptLongRoundedIcon /> },
  { value: "payments", label: "Payments", icon: <PaymentsRoundedIcon /> },
  { value: "products", label: "Products", icon: <Inventory2RoundedIcon /> },
  { value: "credit-notes", label: "Credit Notes", icon: <CreditScoreRoundedIcon />, comingSoon: true },
];

const SalesPage = () => {
  const { companyId } = useParams<{ companyId: string }>();
  const [searchParams, setSearchParams] = useSearchParams();

  const requestedTab = searchParams.get("tab") ?? "invoices";

  const activeTab = tabs.some(
    (tab) => tab.value === requestedTab && !tab.comingSoon
  )
    ? requestedTab
    : "invoices";

  const handleTabChange = (_: React.SyntheticEvent, newValue: string) => {
    setSearchParams({ tab: newValue });
  };

  if (!companyId) {
    return <Typography color="error">Company ID is missing.</Typography>;
  }

  return (
    <Box>

      {/* Sales navigation */}
      <Paper
        elevation={0}
        sx={{
          border: "1px solid #E8ECF2",
          borderRadius: 2.5,
          overflow: "hidden",
        }}
      >
        <Tabs
          value={activeTab}
          onChange={handleTabChange}
          variant="scrollable"
          scrollButtons="auto"
          sx={{
            px: 2,
            minHeight: 60,
            "& .MuiTab-root": {
              minHeight: 60,
              textTransform: "none",
              fontWeight: 600,
              fontSize: 13,
              color: "#667085",
              gap: 1,
            },
            "& .Mui-selected": {
              color: "#244B87",
            },
            "& .MuiTabs-indicator": {
              height: 3,
              borderRadius: "3px 3px 0 0",
              bgcolor: "#244B87",
            },
          }}
        >
          {tabs.map((tab) => (
            <Tab
              key={tab.value}
              value={tab.value}
              label={tab.comingSoon ? `${tab.label} · Soon` : tab.label}
              icon={tab.icon}
              iconPosition="start"
              disabled={tab.comingSoon}
            />
          ))}
        </Tabs>

        {/* Tab content */}
        <Box sx={{ p: { xs: 2, md: 3 }, bgcolor: "#FFFFFF" }}>
          {activeTab === "invoices" && <Invoices companyId={companyId} />}
          {activeTab === "receipts" && <Receipts companyId={companyId} />}
          {activeTab === "payments" && <Payments companyId={companyId} />}
          {activeTab === "products" && <Products companyId={companyId} />}
        </Box>
      </Paper>
    </Box>
  );
};

export default SalesPage;
