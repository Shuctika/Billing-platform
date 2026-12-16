
import {
  Box,
  Chip,
  Grid,
  Paper,
  Typography,
} from "@mui/material";

import {
  BusinessRounded,
  EmailRounded,
  PhoneRounded,
  LocationOnRounded,
  ReceiptLongRounded,
  VerifiedRounded,
} from "@mui/icons-material";

import { useParams } from "react-router-dom";
import { useCompanies } from "../hooks/useCompanies";

const CompanyProfilePage = () => {
  const { companyId } = useParams<{ companyId: string }>();

  const {
    data: companies = [],
    isLoading,
    isError,
  } = useCompanies();

  if (isLoading) {
    return <Typography>Loading company profile...</Typography>;
  }

  if (isError) {
    return (
      <Typography color="error">
        Failed to load company details.
      </Typography>
    );
  }

  const company = companies.find(
    (item) => item.id === companyId
  );

  if (!company) {
    return (
      <Typography color="error">
        Company not found.
      </Typography>
    );
  }

  const DetailItem = ({
    icon,
    label,
    value,
  }: {
    icon: React.ReactNode;
    label: string;
    value?: string | null;
  }) => (
    <Box sx={{ display: "flex", gap: 2, alignItems: "flex-start" }}>
      <Box sx={{ color: "text.secondary", mt: 0.3 }}>
        {icon}
      </Box>

      <Box>
        <Typography variant="body2" color="text.secondary">
          {label}
        </Typography>

        <Typography sx={{fontWeight:500}}>
          {value || "Not provided"}
        </Typography>
      </Box>
    </Box>
  );

  return (
    <Box>
      {/* Company heading */}
      <Box
        sx={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: "flex-start",
          flexWrap: "wrap",
          gap: 2,
          mb: 3,
        }}
      >
        <Box>
          <Typography variant="h5" sx={{fontWeight:700}}>
            {company.name}
          </Typography>

          <Typography color="text.secondary" sx={{ mt: 0.5 }}>
            Company profile and business information
          </Typography>
        </Box>

        <Chip
          label={company.isActive ? "Active" : "Inactive"}
          color={company.isActive ? "success" : "default"}
          size="small"
        />
      </Box>

      <Grid container spacing={3}>
        {/* General Information */}
        <Grid size={{ xs: 12, md: 6 }}>
          <Paper
            variant="outlined"
            sx={{ p: 3, height: "100%", borderRadius: 2 }}
          >
            <Box sx={{ display: "flex", gap: 1, mb: 3 }}>
              <BusinessRounded color="action" />
              <Typography sx={{fontWeight:600}}>
                General Information
              </Typography>
            </Box>

            <Box sx={{ display: "flex", flexDirection: "column", gap: 3 }}>
              <DetailItem
                icon={<BusinessRounded />}
                label="Company Name"
                value={company.name}
              />

              <DetailItem
                icon={<VerifiedRounded />}
                label="Company Code"
                value={company.companyCode}
              />

              <DetailItem
                icon={<ReceiptLongRounded />}
                label="GST Number"
                value={company.gstNumber}
              />
            </Box>
          </Paper>
        </Grid>

        {/* Contact Information */}
        <Grid size={{ xs: 12, md: 6 }}>
          <Paper
            variant="outlined"
            sx={{ p: 3, height: "100%", borderRadius: 2 }}
          >
            <Box sx={{ display: "flex", gap: 1, mb: 3 }}>
              <EmailRounded color="action" />
              <Typography sx={{fontWeight:600}}>
                Contact Information
              </Typography>
            </Box>

            <Box sx={{ display: "flex", flexDirection: "column", gap: 3 }}>
              <DetailItem
                icon={<EmailRounded />}
                label="Email Address"
                value={company.email}
              />

              <DetailItem
                icon={<PhoneRounded />}
                label="Phone Number"
                value={company.phone}
              />

              <DetailItem
                icon={<LocationOnRounded />}
                label="Business Address"
                value={company.address}
              />
            </Box>
          </Paper>
        </Grid>
      </Grid>
    </Box>
  );
};

export default CompanyProfilePage;
