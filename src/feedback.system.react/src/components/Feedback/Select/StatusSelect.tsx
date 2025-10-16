import {FormControl, InputLabel, MenuItem, Select, SelectChangeEvent} from "@mui/material";
import React from "react";

 type StatusSelectItem = {
    key?: string,
    name?: string,
}

const StatusSelectItemList: StatusSelectItem[] = [
    {
        key: 'All',
        name: 'Alle'
    },
    {
        key: 'Pending',
        name: 'Ventende',
    },
    {
        key: 'In progress',
        name: 'Under behandling',
    },
    {
        key: 'Completed',
        name: 'Ferdig'
    }
]

type Props = {
    statusSelected: (status : string) => void
}
const StatusSelect = (props : Props) => {
    const handleStatusChange = (event: SelectChangeEvent<unknown>) => {
        const selectedKey = event.target.value as string;
        props.statusSelected(selectedKey)
    };

    return(

        <FormControl fullWidth><InputLabel id='status-label'>Status-søk</InputLabel>
        <Select
            labelId='status-label'
            fullWidth
            label="Status-søk"
            defaultValue={StatusSelectItemList[0].key}
            onChange={event => handleStatusChange(event)}
        >
            {StatusSelectItemList.map((status, index) => (

                <MenuItem key={index} value={status.key}>{status.name}</MenuItem>

            ))}
        </Select>
        </FormControl>

    )
}

export default StatusSelect