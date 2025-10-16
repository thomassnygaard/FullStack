import React from "react";
import { ThemeProvider} from "@mui/material";

// Local imports
import theme from "./themes/theme";
import AllRoutes from "./routes/AllRoutes";
import './App.css';


function App() {
  return (
      <ThemeProvider theme={theme}>
        <AllRoutes/>
      </ThemeProvider>
  );
}

export default App;