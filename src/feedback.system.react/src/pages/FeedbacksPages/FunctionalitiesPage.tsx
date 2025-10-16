import React, {useState} from "react";
import {Box, useMediaQuery} from "@mui/material";
import DisplayFeedbackSnippets from "../../components/Feedback/DisplayFeedbackSnippets";
import {CATEGORY} from "../../constants/categories";
import CategorySelect from "../../components/Feedback/Select/CategorySelect";

// Local imports
// ...

const FunctionalitiesPage = () => {
    const isSmallScreen = useMediaQuery('(max-width:1000px)')
    const [selectedCategoryId, setSelectedCategoryId] = useState("");

    const handleCategoryChange = (categoryId : string) => {
        setSelectedCategoryId(categoryId)
    }
    return (
        <Box>
            <Box sx={{backgroundColor: 'secondary.main', padding:'16px', pl:'2%', pr:'2%'}} flexDirection={"row"} display={"flex"} justifyContent={"center"}>
                <CategorySelect categorySelected={handleCategoryChange}/>
            </Box>
        <Box sx={{ml:isSmallScreen ? null : '10%', mr:isSmallScreen ? null : '10%'}} height="100%">

            <DisplayFeedbackSnippets  showPrivate={false}
                                      backgroundColor='secondary.main'
                                      feedbackType={CATEGORY.FUNCTIONALITY}
                                      categoryId={selectedCategoryId}
                                      title="Ønsket funksjonaliteter"
        /></Box>
        </Box>

    )
}

export default FunctionalitiesPage;