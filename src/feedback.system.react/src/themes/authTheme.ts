import {createTheme} from "@mui/material";


// Local imports
import theme from "./theme";
import {COLOR} from "../constants/colors";

let authTheme = createTheme(theme,
    {
        components: {
            // DEFAULT INPUT BASE FIELD
            MuiInputBase: {
                styleOverrides: {
                    input: {
                        color: '#f0f4e3'
                    },
                }
            },

            // DEFAULT OUTLINED INPUT
            MuiOutlinedInput: {
                styleOverrides: {
                    notchedOutline: {
                        borderColor: COLOR.TERTIARY_DARK,
                        ":hover": {
                            borderColor: COLOR.PRIMARY_LIGHT
                        }
                    },


                }
            },

            // DEFAULT INPUT LABEL
            MuiInputLabel: {
                styleOverrides: {
                    root: {
                        color: COLOR.TERTIARY_DARK
                    }
                }
            },

        }
    }
)

export default authTheme;