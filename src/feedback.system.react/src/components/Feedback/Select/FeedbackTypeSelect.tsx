import {FormControl, InputLabel, MenuItem, Select, SelectChangeEvent} from "@mui/material";
import React from "react";


export type FeedbackTypeSelectItem = {
    key: string,
    name: string,
}

const FeedbackTypeSelectItemList: FeedbackTypeSelectItem[] = [
    {
        key: 'All',
        name: 'Alle'
    },
    {
        key: 'General',
        name: 'Generell',
    },
    {
        key: 'Functionality',
        name: 'Funksjonalitet',
    },
    {
        key: 'Issue',
        name: 'Feilsituasjon'
    }
]
type Props = {
    feedbackTypeSelected: (feedbackType: string) => void
}
const FeedbackTypeSelect = (props : Props) => {

    const handleFeedbackTypeChange = (event: SelectChangeEvent<unknown>) => {
        const selectedKey = event.target.value as string;
        props.feedbackTypeSelected(selectedKey)
    };

    return(

        <FormControl fullWidth><InputLabel id='type-label'>Type-søk</InputLabel>
            <Select
                labelId='type-label'
                fullWidth
                label="Type-søk"
                onChange={event => handleFeedbackTypeChange(event)}
                defaultValue={FeedbackTypeSelectItemList[0].key}

            >
                {FeedbackTypeSelectItemList.map((feedbackType, index) => (

                    <MenuItem key={index} value={feedbackType.key}>{feedbackType.name}</MenuItem>

                ))}
            </Select>
        </FormControl>

    )
}

export default FeedbackTypeSelect;