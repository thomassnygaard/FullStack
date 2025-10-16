import React from "react";

// Local imports
import CreateFeedback from "../../components/Feedback/CreateFeedback/CreateFeedback";
import {PATH} from "../../constants/paths";

const CreateFeedbackPage = () => {
    return (<div><CreateFeedback redirect_path={PATH.FEEDBACK.HISTORY}/></div>);
}

export default CreateFeedbackPage;