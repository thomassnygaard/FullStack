import {createTheme} from "@mui/material";

// Local imports
import {COLOR} from "../constants/colors";

const DRAWER_WIDTH = 280;

let theme = createTheme({
    palette: {
        primary: {
            main: COLOR.PRIMARY_MAIN,
            light: COLOR.PRIMARY_LIGHT,
            dark: COLOR.PRIMARY_DARK,

        },
        secondary: {
            main: COLOR.SECONDARY_MAIN,
            dark: COLOR.SECONDARY_DARK,
            light: COLOR.SECONDARY_LIGHT
        },
        action: {
            disabled: COLOR.SECONDARY_LIGHT,

        },
        error: {
            main: COLOR.ERROR
        }

    },

    // SETS THE BASE FONT FOR APPLICATION
    typography: {
        fontFamily: 'sans-serif'
    },
    components: {

        // TYPOGRAPHY
        MuiTypography: {
            styleOverrides: {
                root: {
                    color: COLOR.PRIMARY_DARK
                }
            }
        },


        // DEFAULT OUTLINED INPUT
        MuiOutlinedInput: {
            styleOverrides: {
                root: {
                    borderRadius: 0,
                },
            }
        },

        // DEFAULT INPUT FIELD
        MuiInputBase: {
            styleOverrides: {
                root: {}
            }
        },


        // DEFAULT BUTTON
        MuiButton: {
            styleOverrides: {
                root: {
                    borderRadius: 0,
                    backgroundColor: COLOR.TERTIARY_MAIN,
                    color: COLOR.SECONDARY_LIGHT,
                    boxShadow: 'none',
                    ':hover': {
                        filter: 'brightness(120%)',
                        backgroundColor: COLOR.TERTIARY_MAIN,
                    }
                },

            }
        },

        MuiSelect: {
            styleOverrides: {}
        },

        // CUSTOM APP BAR
        MuiAppBar: {
            styleOverrides: {
                root: {
                    boxShadow: 'none'
                }
            }
        },


        // CUSTOM DRAWER
        MuiDrawer: {
            styleOverrides: {
                root: {
                    color: COLOR.PRIMARY_DARK,
                    backgroundColor: COLOR.PRIMARY_DARK,
                    width: DRAWER_WIDTH,
                    flexShrink: 0,
                },
                paper: {
                    width: DRAWER_WIDTH,
                    boxSizing: 'border-box',
                    backgroundColor: COLOR.PRIMARY_DARK
                }
            }
        },

        // DRAWER ITEM ICON
        MuiListItemIcon: {
            styleOverrides: {
                root: {
                    color: COLOR.SECONDARY_MAIN,
                    ":hover": {
                        color: COLOR.PRIMARY_DARK
                    }
                }
            }
        },

        //DRAWER ITEM TEXT
        MuiListItemText: {
            styleOverrides: {
                root: {
                    color: COLOR.SECONDARY_MAIN,
                },
                primary: {
                    color: COLOR.SECONDARY_MAIN,
                }
            }
        },

        //DRAWER ITEM BUTTON
        MuiListItemButton: {
            styleOverrides: {
                root: {
                    ":hover": {
                        backgroundColor: COLOR.PRIMARY_MAIN,
                    },
                    "&:hover .MuiListItemIcon-root": {
                        color: COLOR.PRIMARY_DARK
                    },
                    "&:hover .MuiListItemText-primary": {
                        color: COLOR.PRIMARY_DARK
                    },
                },
            }
        },

        MuiToggleButton: {
            styleOverrides: {
                root: {
                    "&.Mui-selected": {
                        color: COLOR.SECONDARY_MAIN,
                        backgroundColor: COLOR.TERTIARY_LIGHT
                    },

                }
            }
        }


    }
})

theme = createTheme(theme, {
    palette: {
        tertiary: {
            main: COLOR.TERTIARY_MAIN,
            dark: COLOR.TERTIARY_DARK,
            light: COLOR.TERTIARY_LIGHT,
        },
        secondary: {
            darker: COLOR.SECONDARY_DARKER
        }
    }
})

export default theme;
