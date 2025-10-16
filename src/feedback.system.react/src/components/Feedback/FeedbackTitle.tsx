import {useNavigate} from "react-router-dom";
import React, {useEffect, useState} from "react";
import {getFeedbackTitleById} from "../../services/feedbackmanager.service";
import {Link} from "@mui/material";
import {PATH} from "../../constants/paths";


type Props = {
    id : string
}
const FeedbackTitle = (props : Props) => {
    const navigate = useNavigate()
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState<string | undefined>();
    const [title, setTitle] = useState<string>();
    async function handleGetFeedbackTitle() {
        setIsLoading(true)
        try {
            await getFeedbackTitleById(
                props.id,
            ).then(value => {
                setTitle(value.title);
            });
        } catch (error) {
            console.log(error)
            setError("Failed to fetch feedback title");
        }
        setIsLoading(false)
    }

    useEffect(() => {
        handleGetFeedbackTitle();
    }, [props.id])

    return(
        <div>
            <Link onClick={() => navigate(PATH.FEEDBACK.GET + '/' + props.id)}>
            {title}
            </Link>
        </div>
    )
}

export default FeedbackTitle;