import {Box, CircularProgress, Fade, IconButton, Stack, Typography} from "@mui/material";
import React, {useEffect, useState} from "react";
import {CommentModel, deleteComment} from "../../services/commentmanager.service";
import {getUserById, User} from "../../services/auth.service";
import {capitalizeFirst} from "../../utils/stringUtils";
import { Clear} from "@mui/icons-material";
import UserAvatar from "../User/UserAvatar";
import useUser from "../../shared/hooks/useUser";


type Props = {
    comment: CommentModel
    updated: () => void;
}

const CommentSnippet = (props: Props) => {
    const [userIsLoading, setUserIsLoading] = useState(false);
    const [commentIsLoading, setCommentIsLoading] = useState(false);
    const [userError, setUserError] = useState<string | undefined>();
    const [commentError, setCommentError] = useState<string | undefined>();
    const [commentUser, setCommentUser] = useState<User>()
    const {user} = useUser();
    const [deleted, setDeleted] = useState(false);

    const createdAtDate = new Date(props.comment.atCreated);
    const formattedCreatedAt = createdAtDate.toLocaleString();

    async function handleGetUser() {
        setUserIsLoading(true)
        try {
            await getUserById(props.comment.userId).then(value => {
                setCommentUser(value.data)
            });
        } catch (error) {
            console.log(error)
            setUserError("Kunne ikke få tak i bruker.");
        }
        setUserIsLoading(false)
    }

    async function handleDeleteComment() {
        setCommentIsLoading(true);

        try {
            await deleteComment(props.comment.id).then(() => {
                setDeleted(true);
                props.updated();
            });
        } catch (error) {
            setCommentError("Kunne ikke slette kommentar")
        }

        setCommentIsLoading(false);
    }

    // Loads the user when comment is fully fetched.
    useEffect(() => {
        handleGetUser();
    }, [props.comment])

    return (
        <>

                <Fade in={!commentIsLoading}>
                    <Box key={props.comment.id} sx={{
                        borderRadius: "8px",
                        overflow: "hidden",
                        p: "8px",
                        backgroundColor: "secondary.main",
                        filter: "brightness(97%)",
                        mb: '16px',
                        mt: '16px',
                        ":hover": {}
                    }} display="flex" flexDirection="row">
                        <Box display="flex" flexDirection="column" justifyContent="flex-start">
                            <UserAvatar userId={props.comment.userId}/>
                        </Box>
                        <Box flexGrow={1}>
                            <Box
                                sx={{pl: '16px', pr: '16px', pt: '5px', pb: '5px'}}>
                                <Stack
                                    direction="row"
                                    justifyContent="space-between"
                                    alignItems="center"
                                    spacing={1}
                                >
                                    <Box>
                                        {commentUser ?
                                            <Box justifyContent="flex-start" display="flex" flexDirection="row"
                                                 alignItems="center" columnGap={1}>

                                                <Typography

                                                    sx={{
                                                        fontWeight: 'bold',
                                                        overflow: 'hidden',
                                                        display: '-webkit-box',
                                                        WebkitBoxOrient: 'vertical',
                                                        WebkitLineClamp: 1,
                                                        wordBreak: 'break-all',
                                                        flexGrow: 1,
                                                    }}>{capitalizeFirst(commentUser.firstName) + " " + capitalizeFirst(commentUser.lastName)} </Typography>

                                                {
                                                    commentUser ?
                                                        commentUser.role == "admin" ?
                                                            <Box sx={{
                                                                padding: '5px',
                                                                borderRadius: '5px',
                                                                backgroundColor: 'primary.main'
                                                            }} justifyContent="flex-start" display="flex"
                                                                 flexDirection="row">
                                                                <Typography
                                                                    sx={{wordWrap: "break-word"}}>Utvikler</Typography>
                                                            </Box>
                                                            : null
                                                        :
                                                        null
                                                }
                                            </Box>
                                            :
                                            <CircularProgress/>
                                        }
                                    </Box>
                                    {user ? user.id == props.comment.userId || user.role == "admin" ?

                                            <IconButton title="Slett" sx={{
                                                filter: 'brightness(80%)',
                                                borderRadius: 2,
                                                ":hover": {filter: 'brightness(130%)'},
                                            }} onClick={(e) => {
                                                e.stopPropagation();
                                                handleDeleteComment();
                                            }}>
                                                <Clear/>
                                            </IconButton>

                                            : null

                                        : null
                                    }
                                </Stack>
                            </Box>
                            <Box sx={{padding: '16px'}}>
                                <Typography
                                    sx={{
                                        wordBreak: 'break-all',
                                        whiteSpace: 'normal',
                                        maxHeight: '150px',
                                        overflow: 'auto'
                                    }}>{capitalizeFirst(props.comment.text)}</Typography>
                                <Box sx={{pt: '4px'}}>
                                    <Typography color={'lightgrey'}
                                                fontSize={12}>Opprettet: {formattedCreatedAt}</Typography>
                                </Box>
                            </Box>
                        </Box>
                    </Box>
                </Fade>

        </>
    );
}
export default CommentSnippet;