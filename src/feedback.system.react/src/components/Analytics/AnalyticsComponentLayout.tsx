import React, {ReactNode} from "react";
import {Dayjs} from "dayjs";
import {Box, Stack} from "@mui/material";
import {DatePicker, LocalizationProvider} from "@mui/x-date-pickers";
import {AdapterDayjs} from "@mui/x-date-pickers/AdapterDayjs";
import {ChevronRight} from "@mui/icons-material";


type Props = {
    Header: ReactNode,
    Main: ReactNode,
    fromDate: Dayjs;
    toDate: Dayjs;
    handleFromDateChange: (value: Dayjs | null) => void;
    handleToDateChange: (value: Dayjs | null) => void;

    sidePadding: string
}
const AnalyticsComponentLayout = ({Header, Main, fromDate, toDate, handleFromDateChange, handleToDateChange, sidePadding} : Props) => {

    return (
        <Box sx={{pl: sidePadding, pr: sidePadding}} display="flex" justifyContent="center" alignItems="center"
             flexDirection="column">
            <Box sx={{backgroundColor: 'tertiary.main', borderTopRightRadius: '8px', borderTopLeftRadius: '8px', p: '16px', width: 800}} display="flex" justifyContent="center" alignItems="center">
                {Header}
            </Box>
            <Box sx={{backgroundColor: 'secondary.main', borderBottomRightRadius:'8px', borderBottomLeftRadius:'8px', p: '16px', width: 800}}>
                <Stack sx={{width: '100%'}} className="date-range" justifyContent="space-evenly" alignItems="center"
                       flexDirection="row">
                    <LocalizationProvider dateAdapter={AdapterDayjs}>
                        <DatePicker value={fromDate} onChange={handleFromDateChange}/>
                    </LocalizationProvider>
                    <ChevronRight/>
                    <LocalizationProvider dateAdapter={AdapterDayjs}>
                        <DatePicker value={toDate} onChange={handleToDateChange}/>
                    </LocalizationProvider>
                </Stack>
                <Box sx={{mt: '16px'}} display="flex" justifyContent="center" alignItems="center">
                    {Main}
                </Box>
            </Box>
        </Box>
    );
}
export default AnalyticsComponentLayout;