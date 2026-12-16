import { Box, Paper, Tabs, Tab } from "@mui/material";
import {
  Outlet,
  useLocation,
  useNavigate,
  useParams,
} from "react-router-dom";

const CompanyPage = () => {
  const { companyId } = useParams<{ companyId: string }>();
  const location = useLocation();
  const navigate = useNavigate();

  if (!companyId) return null;

  const basePath = `/companies/${companyId}`;

  const activeTab = location.pathname.includes("/sales")
    ? "sales"
    : "profile";

  const handleTabChange = (
    _: React.SyntheticEvent,
    value: string
  ) => {
    navigate(
      value === "profile"
        ? `${basePath}/profile`
        : `${basePath}/sales`
    );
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
        <Tabs value={activeTab} onChange={handleTabChange}>
          <Tab label="Company Profile" value="profile" />
          <Tab label="Sales" value="sales" />
        </Tabs>

        <Box sx={{ p: { xs: 2, md: 3 } }}>
          <Outlet />
        </Box>
      </Paper>
    </Box>
  );
};

export default CompanyPage;