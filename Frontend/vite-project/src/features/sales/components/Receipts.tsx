import { Box, Typography } from "@mui/material";

interface Props {
  companyId: string;
}

const Receipts = ({ companyId }: Props) => {
  return (
    <Box>
      <Typography variant="h6">Receipts</Typography>
      <Typography color="text.secondary">
        Manage receipts for company: {companyId}
      </Typography>
    </Box>
  );
};

export default Receipts;