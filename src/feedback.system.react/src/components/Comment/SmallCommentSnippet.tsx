import {Box, Stack, Typography} from "@mui/material";
import React, {useEffect, useState} from "react";
import {CommentModel} from "../../services/commentmanager.service";
import {getUserById, User} from "../../services/auth.service";
import {capitalizeFirst} from "../../utils/stringUtils";
import UserAvatar from "../User/UserAvatar";


type Props = {
    comment: CommentModel
}

const SmallCommentSnippet = (props: Props) => {
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState<string | undefined>();
    const [user, setUser] = useState<User>()
    async function handleGetUser() {
        setIsLoading(true)
        try {
            await getUserById(props.comment.userId).then(value => {
                setUser(value.data)
            });
        } catch (error) {
            console.log(error)
            setError("Failed to fetch user");
        }
        setIsLoading(false)
    }

    // Loads the user when comment is fully fetched.
    useEffect(() => {
        handleGetUser();
    }, [props.comment])

    return (
        <>
            <Box key={props.comment.id} sx={{borderRadius:  "8px", overflow: "hidden", p: "8px", backgroundColor: "secondary.main",filter:"brightness(97%)", ":hover": {}}} display="flex" flexDirection="row">
                <UserAvatar userId={props.comment.userId}/>
                <Box><Box
                    sx={{pl: '8px', pr: '8px', pt: '5px', pb: '5px'}}>
                    <Stack
                        direction="row"
                        justifyContent="space-between"
                        alignItems="center"
                        spacing={1}
                    >
                        <Box flexGrow={1}>
                            <Typography
                                noWrap
                                sx={{
                                    wordBreak: 'break-all',
                                    whiteSpace: 'normal',
                                    maxHeight: '100%',
                                    overflow: 'hidden',
                                    display: '-webkit-box',
                                    WebkitBoxOrient: 'vertical',
                                    WebkitLineClamp:1,

                                }}>{capitalizeFirst(props.comment.text)}</Typography>
                        </Box>

                    </Stack>
                </Box>
                </Box>
            </Box>
        </>
    );
}
export default SmallCommentSnippet;