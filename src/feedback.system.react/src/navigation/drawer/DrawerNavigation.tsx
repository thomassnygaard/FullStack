import React, {useEffect, useState} from "react";
import {
    AppBar,
    Box, CssBaseline,
    Divider,
    Drawer, IconButton,
    List,
    ListItem,
    ListItemButton,
    ListItemIcon, ListItemText,
    Toolbar,
    Typography, useMediaQuery
} from "@mui/material";
import {useLocation, useNavigate} from "react-router-dom";

// Local imports
import {
    DrawerItems,
} from "./DrawerItem";
import useUser from "../../shared/hooks/useUser";
import {ChevronLeft, MenuOutlined} from "@mui/icons-material";

const DRAWER_WIDTH = 280;

const DrawerNavigation = () => {
    const [open, setOpen] = useState(true);
    const navigate = useNavigate();
    const {user} = useUser();
    const isSmallScreen = useMediaQuery('(max-width:1000px)')

    // Get the current path that the user is on.
    // Used to check if current option endpoint matches the pathname in browser.
    const {pathname} = useLocation();

    // Used to display current option text in appbar
    const [selectedItemText, setSelectedItemText] = useState<string | undefined>();

    // Checks if pathname matches selected endpoint
    useEffect(() => {
        DrawerItems.forEach((list) => {
            list.items.map((option) => {
                if (option.endpoint === pathname) {
                    setSelectedItemText(option.text)
                }
            })
        })
    }, [pathname])


    const handleDrawerOpen = () => {
        setOpen(!open);
    };

    return (
        <Box>
            <CssBaseline/>
            {/** APPBAR IS CUSTOMIZED IN THEME.TS **/}
            <AppBar position="fixed" sx={{
                backgroundColor: 'secondary.light',
                width: open || !isSmallScreen ? `calc(100% - ${DRAWER_WIDTH}px)` : '100%',
                ml: open ? DRAWER_WIDTH : 0,
            }}>
                <Toolbar>
                    {isSmallScreen ?
                        <IconButton
                            color="inherit"
                            aria-label="open drawer"
                            onClick={handleDrawerOpen}
                            edge="start"
                            sx={{mr: 2}} // ...(open && { display: 'none' })
                        >
                            <Box>
                                {open ? <ChevronLeft/> : <MenuOutlined/>}
                            </Box>
                        </IconButton>
                        : null
                    }

                    <Typography color='primary.dark' fontWeight='bold'>
                        {selectedItemText}
                    </Typography>
                </Toolbar>
            </AppBar>
            {/** DRAWER IS CUSTOMIZED IN THEME.TS **/}
            <Drawer variant={isSmallScreen ? 'persistent' : 'permanent'} anchor='left' open={open}
                    sx={{width: open || !isSmallScreen ? DRAWER_WIDTH : 0}}>
                <Box sx={{textAlign: 'center'}}>
                    <Typography sx={{
                        textAlign: "center", pt: 4,
                        color: 'secondary.main', fontSize: 25, fontWeight: 'bold'
                    }}>Asplan Viak</Typography>
                    <Typography sx={{
                        textAlign: "center", pb: 4,
                        color: 'secondary.main', fontSize: 13
                    }}>Employee Feedback System</Typography>
                </Box>
                {DrawerItems.map((list, index) => (
                    <div key={index}>
                        {list.authorizedRoles.includes(user.role) ?
                            <Box>
                                <Divider/>
                                {list.showHeader ?
                                    <List sx={{
                                        borderRadius: list.itemsRoundedEdges ? list.itemsEdgesRadius : 0,
                                        m: 1,
                                        pt: 0,
                                        pb: 0
                                    }}>
                                        <ListItem key={list.header} disablePadding sx={{
                                            backgroundColor: list.itemsBackgroundColor ? list.itemsBackgroundColor : 'primary.dark',
                                            borderTopRightRadius: list.itemsRoundedEdges ? list.itemsEdgesRadius : 0,
                                            borderTopLeftRadius: list.itemsRoundedEdges ? list.itemsEdgesRadius : 0,
                                            filter: `brightness(${list.headerColorBrightness})`
                                        }}>

                                            <ListItemButton disabled={true} sx={{
                                                ":disabled": {
                                                    backgroundColor: list.itemsBackgroundColor,
                                                    filter: 'brightness(140%)'
                                                }
                                            }}>
                                                <ListItemText
                                                    primary={(list.header === 'Konto') ? list.header + ': ' + user.email : list.header}/>
                                            </ListItemButton>
                                        </ListItem>
                                        {list.items.map((option, i, row) => (
                                            <ListItem key={option.key} disablePadding sx={{
                                                borderBottomRightRadius: list.itemsRoundedEdges ? ((i === row.length - 1) ? list.itemsEdgesRadius : 0) : 0,
                                                borderBottomLeftRadius: list.itemsRoundedEdges ? ((i === row.length - 1) ? list.itemsEdgesRadius : 0) : 0,
                                                backgroundColor: option.itemBackgroundColor ? option.itemBackgroundColor : list.itemsBackgroundColor,
                                            }}>
                                                <ListItemButton sx={{
                                                    borderBottomRightRadius: list.itemsRoundedEdges ? ((i === row.length - 1) ? list.itemsEdgesRadius : 0) : 0,
                                                    borderBottomLeftRadius: list.itemsRoundedEdges ? ((i === row.length - 1) ? list.itemsEdgesRadius : 0) : 0,
                                                    ':hover':
                                                        {
                                                            backgroundColor: option.itemBackgroundColor ? option.itemBackgroundColor : list.itemsBackgroundColor,
                                                            filter: (list.itemsBackgroundColor || option.itemBackgroundColor) ? 'brightness(140%)' : null,
                                                        }
                                                }}
                                                                selected={option.endpoint === pathname}
                                                                onClick={() => (option.endpoint !== pathname) ? navigate(option.endpoint) : null}
                                                >
                                                    <ListItemIcon>
                                                        {option.icon}
                                                    </ListItemIcon>
                                                    <ListItemText primary={option.text}/>
                                                </ListItemButton>
                                            </ListItem>
                                        ))}
                                    </List>
                                    :
                                    <List sx={
                                        {
                                            backgroundColor: list.itemsBackgroundColor,
                                            m: 1,
                                            pt: 0,
                                            pb: 0,
                                            borderRadius: list.itemsRoundedEdges ? list.itemsEdgesRadius : 0,
                                        }}>
                                        {list.items.map((option, i, row) => (
                                            <ListItem key={option.key} disablePadding sx={{
                                                borderTopLeftRadius: list.itemsRoundedEdges ? ((i === 0) ? list.itemsEdgesRadius : 0) : 0,
                                                borderTopRightRadius: list.itemsRoundedEdges ? ((i === 0) ? list.itemsEdgesRadius : 0) : 0,
                                                borderBottomRightRadius: list.itemsRoundedEdges ? ((i === row.length - 1) ? list.itemsEdgesRadius : 0) : 0,
                                                borderBottomLeftRadius: list.itemsRoundedEdges ? ((i === row.length - 1) ? list.itemsEdgesRadius : 0) : 0,
                                                backgroundColor: option.itemBackgroundColor ? option.itemBackgroundColor : list.itemsBackgroundColor,

                                            }}>
                                                <ListItemButton sx={
                                                    {
                                                        borderBottomRightRadius: list.itemsRoundedEdges ? ((i === row.length - 1) ? list.itemsEdgesRadius : 0) : 0,
                                                        borderBottomLeftRadius: list.itemsRoundedEdges ? ((i === row.length - 1) ? list.itemsEdgesRadius : 0) : 0,
                                                        borderTopLeftRadius: list.itemsRoundedEdges ? ((i === 0) ? list.itemsEdgesRadius : 0) : 0,
                                                        borderTopRightRadius: list.itemsRoundedEdges ? ((i === 0) ? list.itemsEdgesRadius : 0) : 0,
                                                        ':hover':
                                                            {
                                                                backgroundColor: option.itemBackgroundColor ? option.itemBackgroundColor : list.itemsBackgroundColor,
                                                                filter: (list.itemsBackgroundColor || option.itemBackgroundColor) ? 'brightness(140%)' : null,
                                                            }
                                                    }
                                                }
                                                                selected={option.endpoint === pathname}
                                                                onClick={() => (option.endpoint !== pathname) ? navigate(option.endpoint) : null}>
                                                    <ListItemIcon>
                                                        {option.icon}
                                                    </ListItemIcon>
                                                    <ListItemText primary={option.text}/>
                                                </ListItemButton>
                                            </ListItem>
                                        ))}
                                    </List>

                                }
                            </Box>
                            :
                            null}
                    </div>
                ))}
            </Drawer>
        </Box>
    );
};

export default DrawerNavigation;