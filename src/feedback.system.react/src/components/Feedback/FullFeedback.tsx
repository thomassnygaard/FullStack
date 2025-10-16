import React, {useEffect, useState} from "react";
import {
    Box,
    Button,
    Chip,
    CircularProgress,
    Divider,
    Stack,
    Tooltip,
    Typography,
    useMediaQuery
} from "@mui/material";
import {deleteFeedback, Feedback, getFeedbackById} from "../../services/feedbackmanager.service";
import FeedbackStatus from "./FeedbackStatus";
import {Add, Done, ErrorOutline, Remove, Verified} from "@mui/icons-material";
import DisplayCommentSnippets from "../Comment/DisplayCommentSnippets";
import {capitalizeFirst} from "../../utils/stringUtils";
import CommentForm from "../Comment/CommentForm";
import {getUserById, User} from "../../services/auth.service";
import useUser from "../../shared/hooks/useUser";
import {Roles} from "../../constants/roles";
import StatusChangeDialog from "./StatusChangeDialog";
import LikeComponent from "../Rating/LikeComponent";
import StarComponent from "../Rating/StarComponent";
import UserAvatar from "../User/UserAvatar";
import ImageViewer from "../Image/ImageViewer";
import {translateType} from "../../utils/functionUtils";
import CategoryChip from "./Chips/CategoryChip";
import TypeChip from "./Chips/TypeChip";
import DateFormatted from "../../shared/components/DateFormatted";
import DisplayFeedbackUpdates from "./FeedbackUpdate/DisplayFeedbackUpdates";
import FeedbackUpdateForm from "./FeedbackUpdate/FeedbackUpdateForm";

type Props = {
    feedbackId: string
    side_padding: string


}


const FullFeedback = (props: Props) => {
    const [isLoading, setIsLoading] = useState(true);
    const [isUserLoading, setIsUserLoading] = useState(true);
    const [feedback, setFeedback] = useState<Feedback>();
    const [error, setError] = useState<string | undefined>();
    const [feedbackUser, setFeedbackUser] = useState<User>();
    const [statusUpdated, setStatusUpdated] = useState(false);
    const {user} = useUser();
    const [deleted, setDeleted] = useState(false)
    const [showCommentForm, setShowCommentForm] = useState(false);
    const [commentsUpdated, setCommentsUpdated] = useState(false);
    const [showUpdateForm, setShowUpdateForm] = useState(false);
    const [updatesUpdated, setUpdatesUpdated] = useState(false);
    const [published, setPublished] = useState(false);
    const isSmallScreen = useMediaQuery('(max-width:1000px)')

    const handleGetComments = () => {
        setCommentsUpdated(!commentsUpdated);
    };

    const handleFeedbackPublished = () => {
        setPublished(!published);
    }

    const handleGetUpdates = () => {

        setUpdatesUpdated(!updatesUpdated);
    }

    const handleStatusUpdated = () => {
        setStatusUpdated(!statusUpdated)
    }

    async function handleGetFeedback() {
        setIsLoading(true)
        try {
            await getFeedbackById(props.feedbackId).then(value => {
                value.feedback ? setFeedback(value.feedback) : setError(value.error)
            });
        } catch (error) {
            setError("Kunne ikke laste inn tilbakemelding.");
        }
        setIsLoading(false)
    }

    async function handleDeleteFeedback() {
        try {
            await deleteFeedback(props.feedbackId).then(() => setDeleted(true));
        } catch (error) {

        }
    }

    useEffect(() => {
        if(published) {
            handleGetFeedback()
        }
    }, [published])

    useEffect(() => {
        if (updatesUpdated) {
            setShowUpdateForm(false);

        }
    }, [updatesUpdated])

    async function handleGetUser() {
        setIsUserLoading(true)
        try {
            if (feedback != null) {
                await getUserById(feedback.userId).then(value => {
                    setFeedbackUser(value.data)
                });
            }
        } catch (error) {
            console.log(error)
        }
        setIsUserLoading(false)
    }

    useEffect(() => {
        if (statusUpdated || published) {
            handleGetFeedback()
            setIsLoading(false);
            handleGetUpdates();
        }
        if(statusUpdated && published ) {
            handleGetFeedback()
            setIsLoading(false);
            handleGetUpdates();
        }
    }, [statusUpdated, published])

    useEffect(() => {
        handleGetFeedback();
        setIsLoading(false);
    }, [isLoading])

    useEffect(() => {
        if (feedback != null) {
            handleGetUser();
        }
    }, [feedback])

    const toggleCommentForm = () => {
        setShowCommentForm(!showCommentForm);
    }

    const toggleUpdateForm = () => {
        setShowUpdateForm(!showUpdateForm);
    }

    return (
        <Box sx={{pt:'16px'}}>
            {feedback && !deleted ?
                <Box>
                    <Box sx={{pl: props.side_padding, pr: props.side_padding, mb: '16px'}}>
                        <Stack
                            direction="row"
                            justifyContent="space-between"
                            alignItems="center"
                            spacing={4}
                        >
                            {isSmallScreen ? null : <Typography component={'h1'} variant={'h5'}>Status på tilbakemelding</Typography>}
                            {user.role == Roles.Admin ?
                                <Stack sx={{backgroundColor: 'secondary.main', p: '8px', borderRadius: '8px'}}
                                       spacing={2} direction={isSmallScreen ? "column" : "row"} justifyContent="center"
                                       alignItems="center">
                                    <Typography>Moderator verktøy</Typography>
                                    <StatusChangeDialog feedback={feedback} onStatusSubmit={handleStatusUpdated} onPublishSubmit={handleFeedbackPublished} published={published}
                                                        statusUpdated={statusUpdated}/>
                                    <Button sx={{
                                        borderRadius: 2,
                                        ":hover": {backgroundColor: 'tertiary.main'}
                                    }} onClick={handleDeleteFeedback}>Slett</Button>
                                </Stack>
                                : null}

                            <Stack spacing={2} direction={isSmallScreen ? "column" : "row"} justifyContent="center"
                                   alignItems="center">
                                {feedback ? feedback.category.value != "Empty" ?
                                    <CategoryChip category={feedback.category} showLabel={true}/>
                                    : null : null}
                                {feedback ?
                                    <TypeChip type={translateType(feedback.type)} showLabel={true}/>
                                    : null
                                }
                            </Stack>

                        </Stack>
                    </Box>
                    <FeedbackStatus status={feedback.status.value}/>
                    <Box sx={{height: '100%', pl: props.side_padding, pr: props.side_padding, mb: '16px', mt: '16px'}}>
                        <Stack
                            direction="row"
                            justifyContent="stretch"
                            alignItems="flex-start"
                            divider={isSmallScreen ? null : <Divider orientation="vertical" flexItem/>}
                            spacing={isSmallScreen ? 0 : 4}

                            sx={{
                                display: 'flex',
                                flexDirection: ['column', 'row'],
                                '@media (max-width: 1000px)': {flexDirection: 'column', width: '100%', spacing: 0},
                                width: '100%',
                                height: '100%'
                            }}
                        >
                            <Box flexGrow={1} sx={{width: '65%', '@media (max-width: 1000px)': {width: '100%'}}}>
                                <Stack
                                    direction="row"
                                    justifyContent="space-between"
                                    alignItems="center"
                                    spacing={1}>
                                    <Typography sx={{
                                        display: '-webkit-box',
                                        WebkitBoxOrient: 'vertical',
                                        WebkitLineClamp: 2,
                                        wordBreak: 'break-all',
                                        flexGrow: 1,
                                        overflow: 'hidden'
                                    }} component={'h1'}
                                                variant={'h4'}>{capitalizeFirst(feedback.title)}</Typography>

                                    {feedback ? feedback.status.value === "Completed" ?
                                        <Tooltip title={"Vurder løsningen"}><Box
                                            justifyContent="center" display="flex" flexDirection="row">
                                            <StarComponent ReferenceId={feedback.id}/> </Box></Tooltip> : null : null}
                                    <Box sx={{p: '8px', backgroundColor: 'secondary.main', borderRadius: 4}}
                                         justifyContent="center" display="flex" flexDirection="row">

                                        <LikeComponent ReferenceId={feedback.id}/>
                                    </Box>

                                </Stack>
                                <Divider sx={{mt: '4px'}}/>
                                <DateFormatted label={"Publisert"} color={"secondary.dark"} date={feedback ? feedback.createdAt : ""}/>
                                <Box sx={{
                                    backgroundColor: 'secondary.dark',
                                    filter: 'brightness(110%)',
                                    padding: '16px',
                                    height: '300px',
                                    borderRadius: 4,
                                    mt: '8px',
                                    mb: '8px',

                                }}>
                                    <Typography sx={{
                                        wordBreak: 'break-all',
                                        whiteSpace: 'normal',
                                        maxHeight: '100%',
                                        overflow: 'auto',
                                    }} dangerouslySetInnerHTML={{__html: feedback.text}}/>
                                </Box>

                                {/** Displays the feedback id and user who created it. **/}
                                <Box justifyContent="space-between" alignItems="center" display="flex"
                                     flexDirection="row">
                                    <Typography color={"lightgrey"} fontSize={16}>Id: {feedback.id}</Typography>
                                    {feedback ? feedback.published ?
                                        <Box display="flex" flexDirection="row" alignItems="center" columnGap={1}>
                                            <Chip
                                                sx={{backgroundColor:'primary.main'}}
                                                label={<Typography
                                                    sx={{
                                                        wordBreak: 'break-all',
                                                        whiteSpace: 'normal',
                                                        overflow: 'hidden',
                                                        display: '-webkit-box',
                                                        WebkitBoxOrient: 'vertical',
                                                        WebkitLineClamp: 1,
                                                        maxWidth:'250px',
                                                        fontSize:15
                                                    }}
                                                >Publisert til Azure DevOps</Typography>}
                                                icon={<Done/>}
                                            />
                                        </Box>
                                        :null
                                        :null
                                    }
                                    {feedback ? <UserAvatar userId={feedback.userId} showText={true}/> : null}
                                </Box>
                                    <Typography component={'h1'} variant={'h5'}>Vedlegg</Typography>
                                    <Divider/>
                                    <ImageViewer referenceId={props.feedbackId}/>

                            </Box>
                            <Box sx={{width: '35%', '@media (max-width: 1000px)': {width: '100%'}}}>
                                <Stack
                                    direction="row"
                                    justifyContent="space-between"
                                    alignItems="flex-start"
                                    spacing={4}
                                    sx={{mb: '5px'}}
                                >
                                    <Box>
                                        <Typography component={'h1'} variant={'h5'}>Kommentarer</Typography>
                                    </Box>
                                    <Tooltip title={showCommentForm ? "Lukk kommentarskjema" : "Åpne kommentarskjema"}>
                                        <Button sx={{borderRadius: 2, ":hover": {backgroundColor: 'tertiary.main'}}}
                                                onClick={toggleCommentForm}>{
                                            showCommentForm ? <Remove/> : <Add/>}</Button>
                                    </Tooltip>
                                </Stack>
                                <Divider/>
                                <CommentForm show={showCommentForm} id={feedback.id} userId={feedback.userId}
                                             onCommentSubmit={handleGetComments}/>
                                <Box sx={{height: '100%'}}>
                                    <DisplayCommentSnippets id={feedback.id} commentsUpdated={commentsUpdated}
                                                            onCommentSubmit={handleGetComments}/>
                                </Box>
                            </Box>
                        </Stack>
                        <Divider sx={{mt: '16px', mb: '16px'}}/>

                        <Box>
                            <Stack
                                direction="row"
                                justifyContent="space-between"
                                alignItems="flex-start"
                                spacing={4}
                                sx={{mb: '5px'}}
                            >
                                <Box>
                                    <Typography sx={{
                                        wordBreak: 'break-all',
                                        whiteSpace: 'normal',
                                        maxHeight: '150px',
                                        overflow: 'auto'
                                    }} component={'h1'}
                                                variant={'h5'}>Hendelseslogg</Typography>
                                </Box>
                                {user.role === Roles.Admin ?
                                    <Box display="flex" flexDirection="row" columnGap="16px" alignItems="center">
                                        <Typography>Legg til ny hendelse</Typography>
                                        <Button sx={{borderRadius: 2, ":hover": {backgroundColor: 'tertiary.main'}}}
                                                onClick={toggleUpdateForm}>{
                                            showUpdateForm ? <Remove/> : <Add/>}</Button>
                                    </Box>
                                    : null

                                }
                            </Stack>
                            <Divider/>
                            <FeedbackUpdateForm show={showUpdateForm} feedbackId={feedback.id}
                                                onUpdateSubmit={handleGetUpdates}/>
                            <DisplayFeedbackUpdates feedbackId={feedback.id} updated={updatesUpdated}/>

                        </Box>
                    </Box>
                </Box>
                :
                deleted ?
                    <Box sx={{p: '10%'}} display="flex" justifyContent="center" alignItems="center"
                         flexDirection="column">
                        <Verified sx={{fontSize: 100, p: '16px'}}/>
                        <Typography fontSize="large">Slettet tilbakemelding</Typography>
                    </Box>
                    :
                    error ?
                        <Box sx={{p: '10%'}} display="flex" justifyContent="center" alignItems="center"
                             flexDirection="column">
                            <ErrorOutline sx={{fontSize: 100, p: '16px'}}/>
                            <Typography fontSize="large">Kunne ikke laste tilbakemelding med Id:</Typography>
                            <Typography fontSize="large">{props.feedbackId}</Typography>
                        </Box>
                        :
                        <Box sx={{p: '10%'}} display="flex" justifyContent="center" alignItems="center"
                             flexDirection="column">
                            <CircularProgress/>
                        </Box>
            }

        </Box>

    )
}

export default FullFeedback;