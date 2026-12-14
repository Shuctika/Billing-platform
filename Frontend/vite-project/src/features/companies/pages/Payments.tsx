import { Box, Typography } from "@mui/material";

interface Props {
  companyId: string;
}

const Payments = ({ companyId }: Props) => {
  return (
    <Box>
      <Typography variant="h6">Payment Submissions</Typography>
      <Typography color="text.secondary">
        Manage payments for company: {companyId}
      </Typography>
    </Box>
  );
};

export default Payments;