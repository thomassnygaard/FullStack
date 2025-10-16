import {deleteFeedback, Feedback} from "../../services/feedbackmanager.service";
import {
    Box,
    Fade,
    IconButton,
    Stack,
    Tooltip,
    Typography,
} from "@mui/material";
import React, {useEffect, useState} from "react";
import {useNavigate} from "react-router-dom";
import {PATH} from "../../constants/paths";
import useUser from "../../shared/hooks/useUser";
import {Clear, Comment} from "@mui/icons-material";
import {capitalizeFirst} from "../../utils/stringUtils";
import {Statuses} from "../../constants/statuses";
import {getTotalCommentsByFeedbackId} from "../../services/commentmanager.service";
import LikeComponent from "../Rating/LikeComponent";
import PreviewCommentSnippets from "../Comment/PreviewCommentSnippet";
import UserAvatar from "../User/UserAvatar";
import CategoryChip from "./Chips/CategoryChip";
import TypeChip from "./Chips/TypeChip";
import {translateType} from "../../utils/functionUtils";

interface Props {
    feedback: Feedback,
    backgroundColor: string
    handleFeedbackUpdate: () => void
    showStatus: boolean
    width? : string
}

export function translateStatus(status: string): string {
    switch (status) {
        case Statuses.Pending:
            return "Ventende"
        case Statuses.InProgress:
            return "Under behandling"
        case Statuses.Completed:
            return "Ferdig"
        default:
            return "Ventende"
    }
}

const FeedbackSnippet = (props: Props) => {
    const navigate = useNavigate()
    const {user} = useUser();
    const [deleted, setDeleted] = useState(false)
    const [isLoading, setIsLoading] = useState(false);
    const [referenceId, setReferenceId] = useState<string>();
    const [error, setError] = useState<string | undefined>();
    const [totalComments, setTotalComments] = useState<number>();
    const [totalCommentsIsLoading, setTotalCommentsIsLoading] = useState(false);
    const createdAtDate = new Date(props.feedback.createdAt);
    const formattedCreatedAt = createdAtDate.toLocaleDateString();
    const [isVisible, setIsVisible] = useState(false);

    async function handleGetTotalComments() {
        setTotalCommentsIsLoading(true)
        try {
            await getTotalCommentsByFeedbackId(
                props.feedback.id,
            ).then(value => {
                setTotalComments(value.totalComments);
            });
        } catch (error) {
            console.log(error)
            setError("Failed to fetch comments");
        }
        setTotalCommentsIsLoading(false)
    }

    const handleCommentPreview = () => {
        setIsVisible(!isVisible);
    }

    async function handleDeleteFeedback() {
        try {
            await deleteFeedback(props.feedback.id).then(() => props.handleFeedbackUpdate());

        } catch (error) {

        }
    }

    useEffect(() => {
        handleGetTotalComments();
        setReferenceId(props.feedback.id);
    }, [props.feedback])

    return (
        <>
            {deleted ? null :
                <Fade  in={!isLoading}>
                <Box key={props.feedback.id} sx={{mb: '16px', ":hover": {}}}>
                    <Tooltip title={"Vis full tilbakemelding."}>
                    <Box onClick={() => navigate(PATH.FEEDBACK.GET + '/' + props.feedback.id)} key='header'
                         sx={{
                             backgroundColor: props.backgroundColor,
                             filter: 'brightness(110%)',
                             pt: '12px',
                             pl: '12px',
                             pr: '12px',
                             pb: '6px',
                             borderTopLeftRadius: '8px',
                             borderTopRightRadius: '8px',
                             ":hover": {filter: 'brightness(120%)', cursor: 'pointer'}
                         }}>
                        <Stack
                            direction="row"
                            justifyContent="space-between"
                            alignItems="center"
                            spacing={1}
                        >
                            <Box>
                                <Stack
                                    direction="row"
                                    justifyContent="space-between"
                                    alignItems="center"
                                    spacing={1}>
                                    <Typography
                                        sx={{
                                            overflow: 'hidden',
                                            display: '-webkit-box',
                                            WebkitBoxOrient: 'vertical',
                                            WebkitLineClamp: 1,
                                            wordBreak: 'break-all',
                                            flexGrow: 1,

                                        }}
                                        fontWeight="bold">{capitalizeFirst(props.feedback.title)}</Typography>
                                    {props.showStatus ?
                                        <Box sx={{
                                            backgroundColor: props.backgroundColor,
                                            filter: 'brightness(107%)',
                                            padding: 1,
                                            borderRadius: 2,
                                            display: "flex",
                                            flexDirection: "row",
                                            gap: '15px'
                                        }}>
                                            <Typography>{translateStatus(props.feedback.status.value)}</Typography>
                                        </Box>
                                        :
                                        null
                                    }
                                </Stack>
                            </Box>
                            <Box >
                                {props.feedback.userId === user.id ?

                                        <Tooltip title="Slett">
                                        <IconButton  sx={{
                                            color: props.backgroundColor,
                                            filter: 'brightness(80%)',
                                            borderRadius: 2,
                                            transition: '0.3s',
                                            ":hover": {filter: 'brightness(130%)'},
                                        }} onClick={(e) => {
                                            e.stopPropagation();
                                            handleDeleteFeedback()
                                        }}>
                                            <Clear/>
                                        </IconButton>
                                        </Tooltip>
                                    :
                                    <Typography textAlign="end" sx={{
                                        color: props.backgroundColor,
                                        filter: 'brightness(85%)'
                                    }}>Publisert: {formattedCreatedAt}</Typography>
                                }
                            </Box>
                        </Stack>
                    </Box>
                    </Tooltip>
                    <Box key='main-content'
                         sx={{
                             backgroundColor: props.backgroundColor,
                             pt: 0,
                             pl: '12px',
                             pr: '12px',
                             pb: '12px',
                             filter: 'brightness(110%)',
                             borderBottomLeftRadius: '8px',
                             borderBottomRightRadius: '8px'
                         }}>
                        <Box className="Tags" display="flex" justifyContent="flex-start" flexDirection="row" columnGap={1}>
                            <CategoryChip category={props.feedback.category}/>
                            <TypeChip type={translateType(props.feedback.type)} />
                        </Box>
                        <Typography sx={{
                            pt: 0,
                            wordBreak: 'break-all',
                            whiteSpace: 'normal',
                            maxHeight: '100%',
                            overflow: 'hidden',
                            display: '-webkit-box',
                            WebkitBoxOrient: 'vertical',
                            WebkitLineClamp: 2,
                        }}
                                    dangerouslySetInnerHTML={{__html: props.feedback.text}}
                        />
                        <Box sx={{mt: 2}}>
                            <Stack
                                direction="row"
                                justifyContent="space-between"
                                alignItems="stretch"
                                spacing={4}
                            >
                                <Box sx={{
                                    p: 1,
                                    backgroundColor: props.backgroundColor,
                                    filter: 'brightness(107%)',
                                    borderRadius: 2,
                                }}>
                                    <UserAvatar userId={props.feedback.userId} showText={true}/>
                                </Box>
                                <Box sx={{
                                    backgroundColor: props.backgroundColor,
                                    filter: 'brightness(107%)',
                                    padding: 1,
                                    borderRadius: 2,
                                    display: "flex",
                                    flexDirection: "row",
                                    gap: '15px'
                                }}>
                                    <Stack
                                        direction="row"
                                        justifyContent="space-between"
                                        alignItems="center"
                                        spacing={1}
                                    >
                                        <Tooltip title={isVisible ? "Skjul kommentarer" : "Vis kommentarer"}>
                                        <IconButton onClick={(e) => {
                                            e.stopPropagation();
                                            handleCommentPreview();
                                        }}
                                                    sx={{p: '2px'}}
                                        >
                                            <Comment
                                                sx={{color: "primary.dark", ":hover": {filter: 'brightness(20%)'}}}/>
                                        </IconButton>
                                        </Tooltip>
                                        <Typography sx={{
                                            color: "primary.dark"
                                        }}>{totalComments}</Typography>
                                    </Stack>
                                    { <LikeComponent ReferenceId={props.feedback.id}/>}
                                </Box>
                            </Stack>
                        </Box>

                    </Box>
                    <PreviewCommentSnippets width={props.width} isVisible={isVisible} id={props.feedback.id}/>
                </Box>
                </Fade>

            }
        </>
    );
}

export default FeedbackSnippet;