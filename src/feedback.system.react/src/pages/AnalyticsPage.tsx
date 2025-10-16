import React from "react";
import AnalyticsChart from "../components/Analytics/AnalyticsChart";
import AnalyticsProcessingTime from "../components/Analytics/AnalyticsProcessingTime";
import AnalyticsTotalFeedbacks from "../components/Analytics/AnalyticsTotalFeedbacks";
import {useMediaQuery} from "@mui/material";


const AnalyticsPage = () => {
    const isSmallScreen = useMediaQuery('(max-width:1000px)')

    return (
        <div style={{paddingTop: '16px'}}>
            <AnalyticsChart sidePadding={isSmallScreen ?"2%" : '10%'}/>
            <div style={{marginTop:'16px'}}>
                <AnalyticsProcessingTime sidePadding={isSmallScreen ?"2%" : '10%'}/>
            </div>
            <div style={{marginTop:'16px'}}>
                <AnalyticsTotalFeedbacks sidePadding={isSmallScreen ?"2%" : '10%'}/>
            </div>
        </div>
    );
}

export default AnalyticsPage;