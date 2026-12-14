
import { useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";

import {
  Avatar,
  Box,
  Button,
  Chip,
  IconButton,
  InputAdornment,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TextField,
  Tooltip,
  Typography,
} from "@mui/material";

import AddRoundedIcon from "@mui/icons-material/AddRounded";
import SearchRoundedIcon from "@mui/icons-material/SearchRounded";
import EditRoundedIcon from "@mui/icons-material/EditRounded";
import BusinessRoundedIcon from "@mui/icons-material/BusinessRounded";
import ArrowForwardRoundedIcon from "@mui/icons-material/ArrowForwardRounded";

import { useCompanies } from "../hooks/useCompanies";
import CreateCompanyDialog from "../pages/CreateCompanyDialog";
import type { Company } from "../types/companyTypes";

const CompaniesPage = () => {
  const navigate = useNavigate();

  const { data: companies = [], isLoading, isError } = useCompanies();

  const [search, setSearch] = useState("");
  const [openCreate, setOpenCreate] = useState(false);
  const [selectedCompany, setSelectedCompany] = useState<Company | null>(null);

  const filteredCompanies = useMemo(() => {
    const searchValue = search.trim().toLowerCase();

    return companies.filter((company) =>
      [
        company.name,
        company.companyCode,
        company.email,
      ].some((value) => value?.toLowerCase().includes(searchValue))
    );
  }, [companies, search]);

  const handleCloseDialog = () => {
    setOpenCreate(false);
    setSelectedCompany(null);
  };

  const handleOpenSales = (companyId: string) => {
    navigate(`/companies/${companyId}/sales?tab=invoices`);
  };

  if (isLoading) {
    return <Typography color="text.secondary">Loading companies...</Typography>;
  }

  if (isError) {
    return (
      <Typography color="error">
        Failed to load companies. Please try again.
      </Typography>
    );
  }

  return (
    <Box>
      {/* Page heading */}
      <Box
        sx={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: { xs: "flex-start", sm: "center" },
          flexDirection: { xs: "column", sm: "row" },
          gap: 2,
          mb: 3,
        }}
      >
        <Box>
          <Typography variant="h5" sx={{fontWeight:700,color:"#172B4D"}}>
            Companies
          </Typography>

          <Typography color="text.secondary" sx={{fontSize:14, mt: 0.5 }}>
            Manage your registered companies and their sales operations.
          </Typography>
        </Box>

        <Button
          variant="contained"
          startIcon={<AddRoundedIcon />}
          onClick={() => setOpenCreate(true)}
          sx={{
            textTransform: "none",
            fontWeight: 600,
            px: 2.5,
            py: 1.1,
            borderRadius: 2,
            bgcolor: "#244B87",
            "&:hover": { bgcolor: "#193B70" },
          }}
        >
          Add Company
        </Button>
      </Box>

      {/* Summary */}
      <Box
        sx={{
          display: "grid",
          gridTemplateColumns: { xs: "1fr", sm: "repeat(3, 1fr)" },
          gap: 2,
          mb: 3,
        }}
      >
        {[
          { label: "Total Companies", value: companies.length },
          { label: "Active Companies", value: companies.filter((c) => c.isActive).length },
          { label: "Inactive Companies", value: companies.filter((c) => !c.isActive).length },
        ].map((item) => (
          <Paper
            key={item.label}
            elevation={0}
            sx={{
              p: 2.5,
              border: "1px solid #E8ECF2",
              borderRadius: 2.5,
            }}
          >
            <Typography sx={{fontSize:13}}color="text.secondary">
              {item.label}
            </Typography>

            <Typography sx={{fontSize:26,fontWeight:700,mt: 0.5}}
              color="#172B4D"
            >
              {item.value}
            </Typography>
          </Paper>
        ))}
      </Box>

      {/* Companies table */}
      <Paper
        elevation={0}
        sx={{
          border: "1px solid #E8ECF2",
          borderRadius: 2.5,
          overflow: "hidden",
        }}
      >
        <Box
          sx={{
            p: 2.5,
            display: "flex",
            justifyContent: "space-between",
            alignItems: { xs: "stretch", sm: "center" },
            flexDirection: { xs: "column", sm: "row" },
            gap: 2,
          }}
        >
          <Box>
            <Typography sx={{fontWeight:700}}color="#172B4D">
              All Companies
            </Typography>
            <Typography color="text.secondary" sx={{ mt: 0.3,fontWeight:12 }}>
              {filteredCompanies.length} companies found
            </Typography>
          </Box>

          <TextField
            size="small"
            placeholder="Search companies..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            sx={{
              width: { xs: "100%", sm: 280 },
              "& .MuiOutlinedInput-root": { borderRadius: 2 },
            }}
            slotProps={{
              input: {
                startAdornment: (
                  <InputAdornment position="start">
                    <SearchRoundedIcon fontSize="small" />
                  </InputAdornment>
                ),
              },
            }}
          />
        </Box>

        <TableContainer>
          <Table>
            <TableHead>
              <TableRow sx={{ bgcolor: "#F8FAFC" }}>
                {["Company", "Company Code", "Email", "Phone", "Status", "Actions"].map(
                  (heading) => (
                    <TableCell
                      key={heading}
                      sx={{
                        color: "#667085",
                        fontSize: 12,
                        fontWeight: 700,
                        whiteSpace: "nowrap",
                        py: 1.8,
                      }}
                      align={heading === "Actions" ? "right" : "left"}
                    >
                      {heading}
                    </TableCell>
                  )
                )}
              </TableRow>
            </TableHead>

            <TableBody>
              {filteredCompanies.map((company) => (
                <TableRow
                  key={company.id}
                  hover
                  sx={{ "&:last-child td": { borderBottom: 0 } }}
                >
                  <TableCell sx={{ py: 2 }}>
                    <Box sx={{ display: "flex", alignItems: "center", gap: 1.5 }}>
                      <Avatar
                        variant="rounded"
                        sx={{
                          width: 38,
                          height: 38,
                          bgcolor: "#EEF4FF",
                          color: "#244B87",
                        }}
                      >
                        <BusinessRoundedIcon fontSize="small" />
                      </Avatar>

                      <Typography sx={{fontWeight:600,fontSize:13}}color="#172B4D">
                        {company.name}
                      </Typography>
                    </Box>
                  </TableCell>

                  <TableCell sx={{ fontSize: 13, color: "#475467" }}>
                    {company.companyCode}
                  </TableCell>

                  <TableCell sx={{ fontSize: 13, color: "#475467" }}>
                    {company.email}
                  </TableCell>

                  <TableCell sx={{ fontSize: 13, color: "#475467" }}>
                    {company.phone}
                  </TableCell>

                  <TableCell>
                    <Chip
                      label={company.isActive ? "Active" : "Inactive"}
                      size="small"
                      color={company.isActive ? "success" : "default"}
                      sx={{ fontWeight: 600, fontSize: 11 }}
                    />
                  </TableCell>

                  <TableCell align="right">
                    <Tooltip title="Edit company">
                      <IconButton
                        size="small"
                        onClick={() => setSelectedCompany(company)}
                        sx={{ color: "#667085" }}
                      >
                        <EditRoundedIcon fontSize="small" />
                      </IconButton>
                    </Tooltip>

                    <Tooltip title="Open sales">
                      <span>
                        <IconButton
                          size="small"
                          disabled={!company.isActive}
                          onClick={() => handleOpenSales(company.id)}
                          sx={{
                            ml: 0.5,
                            color: "#244B87",
                          }}
                        >
                          <ArrowForwardRoundedIcon fontSize="small" />
                        </IconButton>
                      </span>
                    </Tooltip>
                  </TableCell>
                </TableRow>
              ))}

              {filteredCompanies.length === 0 && (
                <TableRow>
                  <TableCell colSpan={6} align="center" sx={{ py: 6 }}>
                    <BusinessRoundedIcon
                      sx={{ fontSize: 38, color: "#98A2B3", mb: 1 }}
                    />

                    <Typography sx={{fontWeight:600}}color="#344054">
                      No companies found
                    </Typography>

                    <Typography color="text.secondary" sx={{ mt: 0.5,fontSize:13 }}>
                      Try another search or create a new company.
                    </Typography>
                  </TableCell>
                </TableRow>
              )}
            </TableBody>
          </Table>
        </TableContainer>
      </Paper>

      <CreateCompanyDialog
        open={openCreate || Boolean(selectedCompany)}
        company={selectedCompany}
        onClose={handleCloseDialog}
      />
    </Box>
  );
};

export default CompaniesPage;
