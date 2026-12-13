import { CssBaseline, ThemeProvider } from "@mui/material";
import { QueryClientProvider } from "@tanstack/react-query";

import { theme } from "../theme/theme";
import { queryClient } from "../api/queryClient";
import { BrowserRouter } from "react-router-dom";

interface AppProvidersProps {
  children: React.ReactNode;
}

const AppProviders = ({ children }: AppProvidersProps) => {
  return (
    <QueryClientProvider client={queryClient}>
      <ThemeProvider theme={theme}>
        <CssBaseline />
        <BrowserRouter>
        {children}
        </BrowserRouter>
      </ThemeProvider>
    </QueryClientProvider>
  );
};

export default AppProviders;