import React, {useEffect, useState} from "react";
import {IconButton, Stack, Tooltip, Typography} from "@mui/material";
import {ThumbUp} from "@mui/icons-material";
import {
    createLikeByReferenceId,
    getLikesByReferenceId
} from "../../services/rating.service";

type Props= {
    ReferenceId: string

}

const LikeComponent = ({ReferenceId} : Props) => {
    const [totalLikesIsLoading, setTotalLikesIsLoading] = useState(false);
    const [likeIsLoading, setLikeIsLoading] = useState(false);
    const [error, setError] = useState<string | undefined>();
    const [isLiked, setIsLiked] = useState(false);
    const [totalLikes, setTotalLikes] = useState<number>();

    async function handleLikeReference() {
        setLikeIsLoading(true)
        try {
            const result = await createLikeByReferenceId({referenceId: ReferenceId});

            if (result.succeeded) {
                handleGetTotalLikes();
            }
            console.log(result.error);
            if (result.error) {
                setError(result.error.display)
            }
        } catch (error) {
            console.log(error)
            setError("Failed to like");
        }
        setLikeIsLoading(false)
    }

    async function handleGetTotalLikes() {
        setTotalLikesIsLoading(true)
        try {
            await getLikesByReferenceId(
                ReferenceId,
            ).then(value => {
                setTotalLikes(value.totalLikes.totalLikes);
                setIsLiked(value.totalLikes.isLiked)
            });
        } catch (error) {
            console.log(error)
        }
        setTotalLikesIsLoading(false)
    }

    useEffect(() => {
        handleGetTotalLikes();
    }, [ReferenceId])

    return(
        <>
            <Stack
                direction="row"
                justifyContent="space-between"
                alignItems="center"
                spacing={1}
            >
                <Tooltip title={isLiked ? "Du har likt" : "Vil du like?"}>
                <IconButton onClick={(e) => {
                    e.stopPropagation();
                    handleLikeReference()
                }}
                            sx={{p: '2px'}}
                >
                    <ThumbUp sx={{
                        color: isLiked ? "tertiary.main" : "primary.dark",
                        ":hover": {filter: isLiked ? null : 'brightness(20%)'}
                    }}/>
                </IconButton>
                </Tooltip>
                <Typography sx={{
                    color: "primary.dark"
                }}>{totalLikes}</Typography>
            </Stack>
        </>
    )
}

export default LikeComponent;