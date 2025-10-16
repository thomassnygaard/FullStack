import {Box, Typography} from "@mui/material";
import React from "react";

type Props = {
    date: string;
    color?: string,
    size?: number | string,

    label?: string
};

function DateFormatted(props: Props) {
    const { date } = props;

    const isValidDate = (date: string) => {
        const parsedDate = Date.parse(date);
        return !isNaN(parsedDate);
    }

    const formattedDate = isValidDate(date) ? new Date(date).toLocaleString() : "";

    return (
        <Box display="flex" flexDirection="row">
            <Typography sx={{color : props.color ? props.color : null}}>{props.label ? props.label + ": "+ formattedDate : formattedDate}</Typography>
        </Box>
    );
}

export default DateFormatted;