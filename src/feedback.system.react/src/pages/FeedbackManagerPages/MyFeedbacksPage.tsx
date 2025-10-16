import React, {useState} from "react";
import {Box, useMediaQuery} from "@mui/material";
import DisplayFeedbackSnippets from "../../components/Feedback/DisplayFeedbackSnippets";
import CategorySelect from "../../components/Feedback/Select/CategorySelect";

const MyFeedbacksPage = () => {
    const isSmallScreen = useMediaQuery('(max-width:1000px)')
    const [selectedCategoryId, setSelectedCategoryId] = useState("");

    const handleCategoryChange = (categoryId : string) => {
        setSelectedCategoryId(categoryId)
    }
    return (
        <Box>
            <Box sx={{backgroundColor: 'secondary.main', padding:'16px', pl:'2%', pr:'2%'}} flexDirection={"row"} display={"flex"} justifyContent={"center"} >
                <CategorySelect categorySelected={handleCategoryChange}/>
            </Box>
        <Box sx={{ml:isSmallScreen ? null : '10%', mr:isSmallScreen ? null : '10%'}} >
            <DisplayFeedbackSnippets showPrivate={true}
                                     backgroundColor='secondary.main'
                                     title="Mine tilbakemeldinger"
                                     categoryId={selectedCategoryId}
            />
        </Box>
        </Box>);
}

export default MyFeedbacksPage;