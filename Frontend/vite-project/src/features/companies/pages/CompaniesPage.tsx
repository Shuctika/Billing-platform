
import { useState } from "react";
import { useNavigate } from "react-router-dom";

import {
  Box,
  Button,
  Chip,
  IconButton,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Typography,
  Tooltip,
} from "@mui/material";

import EditIcon from "@mui/icons-material/Edit";

import { useCompanies } from "../hooks/useCompanies";
import CreateCompanyDialog from "../pages/CreateCompanyDialog";
import type { Company } from "../types/companyTypes";

const CompaniesPage = () => {
  const navigate = useNavigate();

  const { data: companies = [], isLoading, isError } = useCompanies();

  const [openCreate, setOpenCreate] = useState(false);
  const [selectedCompany, setSelectedCompany] = useState<Company | null>(null);

  const handleCloseDialog = () => {
    setOpenCreate(false);
    setSelectedCompany(null);
  };

  const handleSelectCompany = (companyId: string) => {
    navigate(`/companies/${companyId}/sales?tab=invoices`);
  };

  if (isLoading) {
    return <Typography>Loading companies...</Typography>;
  }

  if (isError) {
    return (
      <Typography color="error">
        Failed to load companies.
      </Typography>
    );
  }

  return (
    <Box>
      <Box
        sx={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: "center",
          mb: 3,
        }}
      >
        <Typography variant="h5" sx={{ fontWeight: 600 }}>
          Companies
        </Typography>

        <Button
          variant="contained"
          onClick={() => setOpenCreate(true)}
        >
          Add Company
        </Button>
      </Box>

      <TableContainer component={Paper}>
        <Table>
          <TableHead>
            <TableRow>
              <TableCell>Company Name</TableCell>
              <TableCell>Company Code</TableCell>
              <TableCell>Email</TableCell>
              <TableCell>Phone</TableCell>
              <TableCell>Status</TableCell>
              <TableCell align="center">Actions</TableCell>
            </TableRow>
          </TableHead>

          <TableBody>
            {companies.map((company) => (
              <TableRow key={company.id} hover>
                <TableCell>{company.name}</TableCell>
                <TableCell>{company.companyCode}</TableCell>
                <TableCell>{company.email}</TableCell>
                <TableCell>{company.phone}</TableCell>

                <TableCell>
                  <Chip
                    label={company.isActive ? "Active" : "Inactive"}
                    color={company.isActive ? "success" : "default"}
                    size="small"
                  />
                </TableCell>

                <TableCell align="center">
                  <Tooltip title="Edit company">
                    <IconButton
                      size="small"
                      onClick={() => setSelectedCompany(company)}
                    >
                      <EditIcon fontSize="small" />
                    </IconButton>
                  </Tooltip>

                  <Button
                    size="small"
                    onClick={() => handleSelectCompany(company.id)}
                    disabled={!company.isActive}
                  >
                    Open Sales
                  </Button>
                </TableCell>
              </TableRow>
            ))}

            {companies.length === 0 && (
              <TableRow>
                <TableCell colSpan={6} align="center">
                  No companies found.
                </TableCell>
              </TableRow>
            )}
          </TableBody>
        </Table>
      </TableContainer>

      <CreateCompanyDialog
        open={openCreate || Boolean(selectedCompany)}
        company={selectedCompany}
        onClose={handleCloseDialog}
      />
    </Box>
  );
};

export default CompaniesPage;
