import React, {useEffect, useState} from "react";
import Box from "@mui/material/Box";
import {
    Alert,
    Pagination,
   Typography, useMediaQuery
} from "@mui/material";

// Local imports
import {CommentModel, getCommentsById} from "../../services/commentmanager.service";
import CommentSnippet from "./CommentSnippet";
import FeedbackSnippet from "../Feedback/FeedbackSnippet";
import {COLOR} from "../../constants/colors";

type Props = {
    backgroundColor?: string
    id: string
    onCommentSubmit: () => void,
    commentsUpdated: boolean
}


const DisplayCommentSnippets = (props: Props) => {
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState<string | undefined>();
    const [totalComments, setTotalComments] = useState(0);
    const [comments, setComments] = useState<CommentModel[]>();
    const [maxPage, setMaxPage] = useState(1);
    const [page, setPage] = useState(1);
    const [updated, setUpdated] = useState(false);

    const isSmallScreen = useMediaQuery('(max-width:1000px)')

    async function handleGetComments() {
        setIsLoading(true)
        try {
            await getCommentsById(props.id, page, 3).then(value => {
                setComments(value.data.items);
                setMaxPage(value.data.totalPages)
                setTotalComments(value.data.totalCount);
            });

        } catch (error) {
            console.log(error)
            setError("Kunne ikke hente kommentarer");
        }
        setIsLoading(false)
    }


    useEffect(() => {
        handleGetComments();
    }, [page, updated])

    useEffect(() => {
        if (page >= maxPage) {
            setPage(maxPage);
        }
    }, [comments])

    useEffect(() => {
        if (props.commentsUpdated) {
            handleGetComments();
            props.onCommentSubmit();

        }
    }, [props.commentsUpdated])

    useEffect(() => {
        if (updated) {
            handleGetComments();
            handleCommentUpdated();
        }
    }, [updated])

    const handleCommentUpdated = () => {
        setUpdated(!updated);
    }

    const handleChangePage = async (
        event: any | null,
        newPage: number,
    ) => {
        await setPage(newPage);
    };

    return (
        <>
            <Box sx={{height: isSmallScreen ? "100%" : "600px", overflow: "auto", flexGrow: 1}}>
                {totalComments ? <Typography>Totalt antall kommentarer: {totalComments}</Typography> : null}

                {comments ? comments.length === 0 ?
                        <Box sx={{padding: '16px'}}>
                            <Typography>Midlertidig ingen kommentarer. Legg til en kommentar!</Typography>
                        </Box>
                        :
                        comments.map((comment, index) => {
                            return (
                                <Box key={index}>
                                    <CommentSnippet updated={handleCommentUpdated} comment={comment}/>
                                </Box>
                            )

                        })
                    :
                    null
                }

            </Box>
            <Box display="flex" justifyContent="center"
                 sx={{padding: '16px', backgroundColor: 'secondary.main', borderRadius: '8px'}}>
                <Pagination sx={{alignSelf: 'center'}} count={maxPage} page={page} onChange={handleChangePage}/>
                {error && <Alert onClose={() => {
                    setError("")
                }} variant="filled" sx={{marginBottom: 1, borderRadius: 0}} severity="error">{error}</Alert>}
            </Box>
        </>

    )
}


export default DisplayCommentSnippets;