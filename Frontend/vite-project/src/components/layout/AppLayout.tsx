
import {
  AppBar,
  Avatar,
  Box,
  Breadcrumbs,
  Divider,
  Drawer,
  IconButton,
  List,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  Toolbar,
  Typography,
} from "@mui/material";

import DashboardRoundedIcon from "@mui/icons-material/DashboardRounded";
import BusinessRoundedIcon from "@mui/icons-material/BusinessRounded";
import NotificationsNoneRoundedIcon from "@mui/icons-material/NotificationsNoneRounded";
import NavigateNextRoundedIcon from "@mui/icons-material/NavigateNextRounded";
import LayersRoundedIcon from "@mui/icons-material/LayersRounded";

import { Link as RouterLink, Outlet, useLocation } from "react-router-dom";

const DRAWER_WIDTH = 256;

const navigationItems = [
  {
    label: "Dashboard",
    path: "/",
    icon: <DashboardRoundedIcon />,
  },
  {
    label: "Companies",
    path: "/companies",
    icon: <BusinessRoundedIcon />,
  },
];

const AppLayout = () => {
  const location = useLocation();

  const isSalesPage = location.pathname.includes("/sales");
  const isCompaniesPage = location.pathname.startsWith("/companies");

  const pageTitle = isSalesPage
    ? "Sales Management"
    : isCompaniesPage
      ? "Companies"
      : "Dashboard";

  return (
    <Box sx={{ display: "flex", minHeight: "100vh", bgcolor: "#F5F7FA" }}>
      {/* Sidebar */}
      <Drawer
        variant="permanent"
        sx={{
          width: DRAWER_WIDTH,
          flexShrink: 0,
          "& .MuiDrawer-paper": {
            width: DRAWER_WIDTH,
            boxSizing: "border-box",
            borderRight: "1px solid #E8ECF2",
            bgcolor: "#FFFFFF",
          },
        }}
      >
        {/* Brand */}
        <Box
          sx={{
            height: 72,
            display: "flex",
            alignItems: "center",
            px: 3,
            gap: 1.5,
          }}
        >
          <Box
            sx={{
              width: 38,
              height: 38,
              borderRadius: 2,
              bgcolor: "#172B4D",
              display: "flex",
              alignItems: "center",
              justifyContent: "center",
            }}
          >
            <LayersRoundedIcon sx={{ color: "#FFFFFF" }} />
          </Box>

          <Box>
            <Typography sx={{fontWeight:700,fontSize:17}} color="#172B4D">
              SalesDesk
            </Typography>
            <Typography sx={{fontSize:11}} color="text.secondary">
              BUSINESS MANAGEMENT
            </Typography>
          </Box>
        </Box>

        <Divider sx={{ borderColor: "#EEF0F4" }} />

        {/* Navigation */}
        <Box sx={{ px: 2, py: 3 }}>
          <Typography
            sx={{
              px: 1.5,
              mb: 1.5,
              fontSize: 11,
              fontWeight: 700,
              color: "#98A2B3",
              letterSpacing: 1,
            }}
          >
            WORKSPACE
          </Typography>

          <List disablePadding>
            {navigationItems.map((item) => {
              const active =
                item.path === "/"
                  ? location.pathname === "/"
                  : location.pathname.startsWith(item.path);

              return (
                <ListItemButton
                  key={item.path}
                  component={RouterLink}
                  to={item.path}
                  sx={{
                    mb: 0.5,
                    py: 1.2,
                    px: 1.5,
                    borderRadius: 2,
                    color: active ? "#244B87" : "#667085",
                    bgcolor: active ? "#EEF4FF" : "transparent",
                    "&:hover": {
                      bgcolor: active ? "#EEF4FF" : "#F7F8FA",
                    },
                  }}
                >
                  <ListItemIcon
                    sx={{
                      minWidth: 38,
                      color: "inherit",
                    }}
                  >
                    {item.icon}
                  </ListItemIcon>

                  <ListItemText
                    primary={item.label}
                    slotProps={{
                      primary: {
                        sx: {fontSize: 14,fontWeight: active ? 600 : 500,}
                            ,}
                          ,}
                        }/>
                </ListItemButton>
              );
            })}
          </List>
        </Box>

        <Box sx={{ mt: "auto", p: 2 }}>
          <Divider sx={{ mb: 2, borderColor: "#EEF0F4" }} />
          <Typography sx={{fontSize:11}}color="text.secondary">
            SalesDesk v1.0
          </Typography>
        </Box>
      </Drawer>

      {/* Main workspace */}
      <Box sx={{ flexGrow: 1, minWidth: 0 }}>
        {/* Topbar */}
        <AppBar
          position="sticky"
          elevation={0}
          sx={{
            bgcolor: "#FFFFFF",
            color: "#172B4D",
            borderBottom: "1px solid #E8ECF2",
          }}
        >
          <Toolbar
            sx={{
              minHeight: "72px !important",
              px: { xs: 2, md: 4 },
              justifyContent: "space-between",
            }}
          >
            <Box>
              <Typography sx={{fontWeight:700,fontSize:18}}>
                {pageTitle}
              </Typography>

              <Breadcrumbs
                separator={<NavigateNextRoundedIcon sx={{ fontSize: 15 }} />}
                sx={{ mt: 0.3 }}
              >
                <Typography sx={{fontSize:12}}color="text.secondary">
                  Workspace
                </Typography>
                <Typography sx={{fontSize:12}}color="#344054">
                  {pageTitle}
                </Typography>
              </Breadcrumbs>
            </Box>

            <Box sx={{ display: "flex", alignItems: "center", gap: 2 }}>
              <IconButton sx={{ color: "#667085" }}>
                <NotificationsNoneRoundedIcon />
              </IconButton>

              <Divider orientation="vertical" flexItem />

              <Avatar
                sx={{
                  width: 36,
                  height: 36,
                  bgcolor: "#E8EEF9",
                  color: "#244B87",
                  fontSize: 14,
                  fontWeight: 700,
                }}
              >
                U
              </Avatar>
            </Box>
          </Toolbar>
        </AppBar>

        {/* Page content */}
        <Box
          component="main"
          sx={{
            p: { xs: 2, md: 4 },
            maxWidth: 1600,
            mx: "auto",
            minHeight: "calc(100vh - 72px)",
          }}
        >
          <Outlet />
        </Box>
      </Box>
    </Box>
  );
};

export default AppLayout;
