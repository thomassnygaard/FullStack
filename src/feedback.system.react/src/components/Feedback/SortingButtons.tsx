import React, {useEffect, useState} from "react";
import {Box, ToggleButton, ToggleButtonGroup} from "@mui/material";

type Props = {
    setSortBy: (value : string) => void
}

const SortingButtons = (props : Props) => {
    const [sortBy, setSortBy] = useState('time-dec');

    const handleChange = (
        event: React.MouseEvent<HTMLElement>,
        newSortBy: string,
    ) => {
        if (newSortBy !== null) {
            if (sortBy != newSortBy) {
                setSortBy(newSortBy);
            } else {
                setSortBy(sortBy)
            }
        }
    };

    useEffect(() => {
        props.setSortBy(sortBy);
    }, [ sortBy])


    return(
        <Box>
            <ToggleButtonGroup

                value={sortBy}
                exclusive
                onChange={handleChange}
                aria-label="Platform"

            >
                <ToggleButton sx={{pt:'5px', pb: '5px', pl: '10px', pr: '10px',fontSize:10}} value="like">Vurdering</ToggleButton>
                <ToggleButton sx={{pt:'5px', pb: '5px', pl: '10px', pr: '10px',fontSize:10}}  value="time-asc">Tid Stigende</ToggleButton>
                <ToggleButton sx={{pt:'5px', pb: '5px', pl: '10px', pr: '10px', fontSize:10}}  value="time-dec">Tid Synkende</ToggleButton>
            </ToggleButtonGroup>
        </Box>
    );
}

export default SortingButtons;