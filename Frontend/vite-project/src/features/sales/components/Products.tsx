import { Box, Typography } from "@mui/material";

interface Props {
  companyId: string;
}

const Products = ({ companyId }: Props) => {
  return (
    <Box>
      <Typography variant="h6">Products</Typography>
      <Typography color="text.secondary">
        Manage products for company: {companyId}
      </Typography>
    </Box>
  );
};

export default Products;