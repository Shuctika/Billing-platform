
import {
  Box,
  Paper,
  Tabs,
  Tab,
} from "@mui/material";

import ReceiptLongRoundedIcon from "@mui/icons-material/ReceiptLongRounded";
import PaymentsRoundedIcon from "@mui/icons-material/PaymentsRounded";
import Inventory2RoundedIcon from "@mui/icons-material/Inventory2Rounded";
import DescriptionRoundedIcon from "@mui/icons-material/DescriptionRounded";
import CreditScoreRoundedIcon from "@mui/icons-material/CreditScoreRounded";

import {
  Outlet,
  useLocation,
  useNavigate,
  useParams,
} from "react-router-dom";

const tabs = [
  {
    value: "invoices",
    label: "Invoices",
    icon: <DescriptionRoundedIcon />,
  },
  {
    value: "receipts",
    label: "Receipts",
    icon: <ReceiptLongRoundedIcon />,
  },
  {
    value: "payments",
    label: "Payments",
    icon: <PaymentsRoundedIcon />,
  },
  {
    value: "products",
    label: "Products",
    icon: <Inventory2RoundedIcon />,
  },
  {
    value: "credit-notes",
    label: "Credit Notes",
    icon: <CreditScoreRoundedIcon />,
    comingSoon: true,
  },
];

const SalesPage = () => {
  const { companyId } = useParams<{ companyId: string }>();
  const location = useLocation();
  const navigate = useNavigate();

  if (!companyId) {
    return <p>Company ID is missing.</p>;
  }

  const basePath = `/companies/${companyId}/sales`;

  const activeTab =
    tabs.find((tab) =>
      location.pathname.startsWith(`${basePath}/${tab.value}`)
    )?.value ?? "invoices";

  const handleTabChange = (
    _: React.SyntheticEvent,
    newValue: string
  ) => {
    navigate(`${basePath}/${newValue}`);
  };

  return (
    <Box>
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
              label={
                tab.comingSoon
                  ? `${tab.label} · Soon`
                  : tab.label
              }
              icon={tab.icon}
              iconPosition="start"
              disabled={tab.comingSoon}
            />
          ))}
        </Tabs>

        <Box sx={{ p: { xs: 2, md: 3 }, bgcolor: "#FFFFFF" }}>
          <Outlet />
        </Box>
      </Paper>
    </Box>
  );
};

export default SalesPage;
