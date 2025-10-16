import React from "react";

// Local imports
import CreateFeedback from "../../components/Feedback/CreateFeedback/CreateFeedback";
import {PATH} from "../../constants/paths";
import {useParams} from "react-router-dom";
import FullFeedback from "../../components/Feedback/FullFeedback";
import {Box, Typography} from "@mui/material";

const FullFeedbackPage = () => {
    const {id} = useParams();
    return (
        <Box>
            {id != null ? <FullFeedback side_padding={'10%'} feedbackId={id}/> :
                <Typography>Ugyldig tilbakemeldingsid</Typography>}
        </Box>
    );
}

export default FullFeedbackPage;