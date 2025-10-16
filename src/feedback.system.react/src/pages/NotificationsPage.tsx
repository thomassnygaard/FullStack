import React from "react";
import Notifications from "../components/Notification/Notifications";
import {Box, useMediaQuery} from "@mui/material";


const NotificationsPage = () => {
    const isSmallScreen = useMediaQuery('(max-width:1000px)')
    return(
        <div><Box sx={ {pl: isSmallScreen ? "2%" : '10%',pr: isSmallScreen ? "2%" : '10%'}}>
        <Notifications />
        </Box>
    </div>)
}


export default NotificationsPage;