import React from "react";
import {Box, Typography, useMediaQuery} from "@mui/material";
import CategoryTable from "../components/Feedback/Category/CategoryTable";

type Props = {

}

const SettingsPage = (props : Props) => {
    const isSmallScreen = useMediaQuery('(max-width:1000px)')

    return(
        <Box sx={{pr: isSmallScreen ? '2%' : '10%',pl: isSmallScreen ? '2%' : '10%', pt:'16px'}} justifyContent={"center"} display={"flex"} flexDirection={"column"}>

            <CategoryTable/>
            <Typography fontSize={20} fontWeight={"bold"}>Flere innstillinger vil komme senere...</Typography>
        </Box>
    )
}

export default SettingsPage;