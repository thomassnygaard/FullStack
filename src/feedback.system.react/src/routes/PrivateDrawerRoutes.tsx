import React, {ReactNode} from "react";
import {Navigate, Outlet} from "react-router-dom";
import {Box, Toolbar} from "@mui/material";

// Local imports
import Notifications from "../components/Notification/Notifications";
import {PATH} from "../constants/paths";
import useToken from "../shared/hooks/useToken";

type Props = {
    drawer: ReactNode
}

// This route adds a drawer beside the chosen page.
// Only authenticated users can access this.
const PrivateDrawerRoutes = ({drawer}: Props) => {
    const {token} = useToken()

    return (
        token ?
            <Box display='flex' sx={{height: '100vh'}}>
                {drawer}
                <Box component="main" sx={{flexGrow: 1}}>
                    <Toolbar/>
                    <Outlet/>
                    {/*<Grid container spacing={2}>*/}
                    {/*    <Grid item xs={9}><Outlet/></Grid>*/}
                    {/*    <Grid item xs={3}><Notifications/></Grid>*/}
                    {/*</Grid>*/}
                </Box>
            </Box>
            :
            <Navigate to={PATH.LOGIN}/>
    );
}

export default PrivateDrawerRoutes;