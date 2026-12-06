import * as React from "react";
import AppBar from "@mui/material/AppBar";
import Box from "@mui/material/Box";
import Toolbar from "@mui/material/Toolbar";
import Typography from "@mui/material/Typography";
import Container from "@mui/material/Container";
import { Outlet } from "react-router";

export function UnauthenticatedLayout() {
  return (
    <>
      <AppBar position="static" sx={{ backgroundColor: "#1976d2", height: 60 }}>
        <Container maxWidth="xl">
          <Toolbar disableGutters>
            <Typography
              variant="h6"
              noWrap
              component="div"
              sx={{
                flexGrow: 1,
                fontWeight: "bold",
                color: "white",
                textDecoration: "none",
              }}
            >
              Planning Poker
            </Typography>
          </Toolbar>
        </Container>
      </AppBar>

      <Box
        sx={{
          padding: "32px",
          margin: "16px auto",
          maxWidth: "1200px",
        }}
      >
        <Outlet />
      </Box>
    </>
  );
}
