import React, {useEffect, useState} from "react";
import {
    createStarByFeedbackId,
    getStarsByFeedbackId
} from "../../services/rating.service";
import { Rating, Stack, Typography} from "@mui/material";

type Props = {
    ReferenceId : string
}

const StarComponent = ({ReferenceId} : Props) => {
    const [starIsLoading, setStarIsLoading] = useState(false);
    const [error, setError] = useState<string | undefined>();

    // Average stars
    const [averageStars, setAverageStars] = useState<number>(0);

    // Personal stars
    const [stars, setStars] = useState<number>(0)

    // Set star
    const [star, setStar] = useState(0);

    async function handleStarFeedback() {
        setStarIsLoading(true)
        try {
            const result = await createStarByFeedbackId({referenceId: ReferenceId, value:star });

            if (result.succeeded) {
                handleGetFeedbackStars();
            }
            if (result.error) {
                setError(result.error.display)
            }
        } catch (error) {
            console.log(error)
            setError("Failed to like");
        }
        setStarIsLoading(false)
    }

    async function handleGetFeedbackStars() {
        setStarIsLoading(true)
        try {
            const result = await getStarsByFeedbackId( ReferenceId);

            if (result.succeeded) {
                if(result.averageStars) {
                    setAverageStars(result.averageStars.averageStars);
                    setStars(result.averageStars.star);
                }
            }
            console.log(result.error);
            if (result.error) {
                setError(result.error.display)
            }
        } catch (error) {
            console.log(error)
            setError("Failed to like");
        }
        setStarIsLoading(false)
    }

    useEffect(() => {
        handleGetFeedbackStars();
    }, [])

    useEffect(() => {
        if(star != 0) {
            handleStarFeedback();
        }
    }, [star])


    const handleStarChange = (event: React.ChangeEvent<{}>, newValue: number | null) => {
        if(newValue != null) {
            setStar(newValue);
        }
    };

    return(
        <>
            <Stack
                direction="column"
                justifyContent="space-between"
                alignItems="center"
                spacing={1}
                sx={{borderRadius:4, p:'8px', backgroundColor:'secondary.main'}}
            >
                <Typography fontSize={10}>Gjennomsnitt: {averageStars}</Typography>
                <Rating color="primary.dark" name="half-rating" value={averageStars} defaultValue={averageStars} precision={0.5} onChange={handleStarChange} />

            </Stack>
        </>
    )



}

export default StarComponent;