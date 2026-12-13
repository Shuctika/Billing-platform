import { Box, Typography } from "@mui/material";

interface Props {
  companyId: string;
}

const Invoices = ({ companyId }: Props) => {
  return (
    <Box>
      <Typography variant="h6">Invoices</Typography>
      <Typography color="text.secondary">
        Manage invoices for company: {companyId}
      </Typography>
    </Box>
  );
};

export default Invoices;