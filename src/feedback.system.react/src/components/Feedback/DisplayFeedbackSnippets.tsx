import React, {useEffect, useRef, useState} from "react";
import {Feedback, getFeedbacksWithSorting} from "../../services/feedbackmanager.service";
import Box from "@mui/material/Box";
import {
    Alert,

    CircularProgress, Divider,
 Pagination,
 Stack,
Typography, useMediaQuery
} from "@mui/material";

// Local imports
import FeedbackSnippet from "./FeedbackSnippet";
import FeedbackComponentLayout from "./FeedbackComponentLayout";
import UsersSelect from "../User/UsersSelect";
import {User} from "../../services/auth.service";
import StatusSelect from "./Select/StatusSelect";
import FeedbackTypeSelect from "./Select/FeedbackTypeSelect";
import SortingButtons from "./SortingButtons";
import {FeedbackTypeDisplay, translateType} from "../../utils/functionUtils";

type Props = {
    feedbackType?: string,
    status?: string,
    showPrivate: boolean
    backgroundColor?: string
    categoryId?: string
    width?: string
    height?: string
    title: string
}

const DisplayFeedbackSnippets = (props: Props) => {
    const [isLoading, setIsLoading] = useState(false);
    const [sortBy, setSortBy] = useState('');
    const [error, setError] = useState<string | undefined>();
    const [feedbacks, setFeedbacks] = useState<Feedback[]>();
    const [maxPage, setMaxPage] = useState(1);
    const [page, setPage] = useState(1)
    const [feedbackType, setFeedbackType] = useState<FeedbackTypeDisplay>()
    const [feedbackUpdated, setFeedbackUpdated] = useState(false)
    const [selectedUser, setSelectedUser] = useState<User |null>()
    const [selectedStatus, setSelectedStatus] = useState<string>()
    const [selectedFeedbackType, setSelectedFeedbackType] = useState<string>()
    const isSmallScreen = useMediaQuery('(max-width:1000px)')
    async function handleGetFeedbacks() {
        setIsLoading(true)
        try {
            await getFeedbacksWithSorting(
                props.feedbackType ? props.feedbackType : (selectedFeedbackType ? selectedFeedbackType != "All" ? selectedFeedbackType : "" : "") ,
                sortBy,
                page,
                3,
                props.showPrivate,
                (selectedUser ? selectedUser.id : ""),
                props.status ? props.status :  (selectedStatus ? selectedStatus != "All" ? selectedStatus : "" : ""),
                props.categoryId ? props.categoryId : ""
            ).then(value => {
                setFeedbacks(value.data.items);
                setMaxPage(value.data.totalPages)
            });
            setFeedbackType(translateType(props.feedbackType ? props.feedbackType : selectedFeedbackType ? selectedFeedbackType : ""))
        } catch (error) {
            console.log(error)
            setError("Failed to fetch feedbacks");
        }
        setIsLoading(false)
    }

    const handleFeedbackUpdate = () => {
        setFeedbackUpdated(!feedbackUpdated);
    };

    useEffect(() => {
        if(page >= maxPage) {
            setPage(maxPage);
        }
    }, [feedbacks])

    useEffect(() => {
        handleGetFeedbacks();
    }, [page])

    useEffect(() => {
        handleGetFeedbacks()
    }, [selectedUser, selectedStatus, selectedFeedbackType, sortBy])

    useEffect(() => {
        if (feedbackUpdated) {
            handleGetFeedbacks();
            handleFeedbackUpdate();
        }
    }, [feedbackUpdated])

    useEffect(() => {
        handleGetFeedbacks();
    }, [props.categoryId])

    const handleChangePage = async (
        event: any | null,
        newPage: number,
    ) => {
        await setPage(newPage);
    };

    return (
        <FeedbackComponentLayout
            Header={
            <Box>
                <Stack direction="row"
                       alignItems="center"
                       spacing={1}
                       flexGrow={1}
                >
                <Typography fontSize={13}>{props.title}</Typography>
                <SortingButtons  setSortBy={setSortBy} />
                </Stack>
            </Box>}
            Main={
                <Box height="">
                    <Box sx={{pb: '16px', }}>
                        <Stack direction="row"
                               justifyContent="space-evenly"
                               alignItems="flex-start"
                               divider={<Divider orientation="vertical" flexItem/>}
                               spacing={1}
                               flexGrow={1}
                        >
                            {props.showPrivate ? null : <UsersSelect userSelected={setSelectedUser}/>}
                            {props.status ? null : <StatusSelect statusSelected={setSelectedStatus}/> }
                            {props.feedbackType ? null : <FeedbackTypeSelect feedbackTypeSelected={setSelectedFeedbackType}/>}

                        </Stack>
                    </Box>
                    <Box width={isSmallScreen ?  "auto" : props.width ? props.width : "auto" }  >
                    {feedbacks ? feedbacks.length === 0 ?
                        <Box sx={{padding: '16px'}}>
                            <Typography>Det er ingen tilbakemeldinger akkurat nå.</Typography>
                        </Box>
                        : feedbacks.map((feedback, index) => {
                            return (<FeedbackSnippet handleFeedbackUpdate={handleFeedbackUpdate}
                                                     backgroundColor={translateType(feedback.type).color}
                                                     width={props.width ? props.width : undefined}
                                                     key={index} feedback={feedback} showStatus={!props.status}/>)
                        }) : null}
                    {isLoading ?
                        <Box display="flex" justifyContent="center" alignItems="center">
                        <CircularProgress/>
                        </Box>
                        :
                        null}
                    </Box>
                </Box>
            }
            Footer={
                <Box sx= {{ overflowY: "visible"}}display="flex" justifyContent="center">
                    <Pagination count={maxPage} page={page} onChange={handleChangePage}/>
                    {error && <Alert onClose={() => {
                        setError("")
                    }} variant="filled" sx={{marginBottom: 1, borderRadius: 0}} severity="error">{error}</Alert>}
                </Box>
            }
            mainColor={props.backgroundColor}
            height={props.height ? isSmallScreen ? "auto" : props.height : "auto"}
            rounded={true}
        />
    )
}


export default DisplayFeedbackSnippets;