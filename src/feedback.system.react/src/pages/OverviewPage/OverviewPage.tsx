import React, {useState} from "react";
import useUser from "../../shared/hooks/useUser";
import {Box, Stack, useMediaQuery} from "@mui/material";
import DisplayFeedbackSnippets from "../../components/Feedback/DisplayFeedbackSnippets";
import {Statuses} from "../../constants/statuses";
import { ChevronRight} from "@mui/icons-material";
import CategorySelect from "../../components/Feedback/Select/CategorySelect";


export default function OverviewPage() {
    const {user} = useUser();
    const isSmallScreen = useMediaQuery('(max-width:1000px)')
    const [selectedCategoryId, setSelectedCategoryId] = useState("");

    const handleCategoryChange = (categoryId : string) => {
        setSelectedCategoryId(categoryId)
    }

    return (
        <Box display="flex" flexDirection="column" justifyContent="center">
            <Box sx={{backgroundColor: 'secondary.main', padding:'16px', pl:'2%', pr:'2%'}} flexDirection={"row"} display={"flex"} justifyContent={"center"}>
                <CategorySelect categorySelected={handleCategoryChange}/>
            </Box>
            <Stack
                direction="row"
                justifyContent="center"
                sx={{
                    flexDirection: ['column', 'row'],
                    '@media (max-width: 1000px)': {flexDirection: 'column', width: '100%', spacing: 0}
                }}
            >
                <DisplayFeedbackSnippets showPrivate={false} backgroundColor='secondary.main'
                                         status={Statuses.Pending}
                                         title="Ventende"
                                         width="450px"
                                         categoryId={selectedCategoryId}
                />
                {isSmallScreen ? null : <ChevronRight sx={{mt:'32px'}}/>}
                <DisplayFeedbackSnippets showPrivate={false} backgroundColor='secondary.main'
                                         status={Statuses.InProgress}
                                         title="Under behandling"
                                         width="450px"
                                         categoryId={selectedCategoryId}
                />
                {isSmallScreen ? null : <ChevronRight sx={{mt:'32px'}}/>}
                <DisplayFeedbackSnippets showPrivate={false} backgroundColor='secondary.main'
                                         status={Statuses.Completed}
                                         title="Ferdig"
                                         width="450px"
                                         categoryId={selectedCategoryId}
                />

            </Stack>
        </Box>
    )
}