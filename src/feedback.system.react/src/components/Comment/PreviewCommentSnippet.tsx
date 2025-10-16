import React, {useEffect, useState} from "react";
import Box from "@mui/material/Box";
import {
    Alert,
    Link,
    Stack,
    Typography, useMediaQuery
} from "@mui/material";

// Local imports
import {CommentModel, getCommentsById} from "../../services/commentmanager.service";
import CommentSnippet from "./CommentSnippet";
import FeedbackSnippet from "../Feedback/FeedbackSnippet";
import {COLOR} from "../../constants/colors";
import {PATH} from "../../constants/paths";
import {useNavigate} from "react-router-dom";
import SmallCommentSnippet from "./SmallCommentSnippet";

type Props = {
    backgroundColor?: string
    isVisible: boolean;
    id: string
    width?: string
}


const PreviewCommentSnippets = (props: Props) => {
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState<string | undefined>();
    const [comments, setComments] = useState<CommentModel[]>();
    const [maxPage, setMaxPage] = useState(1);
    const [page, setPage] = useState(1);
    const navigate = useNavigate()
    const isSmallScreen = useMediaQuery('(max-width:1000px)')
    const [isSnippetSmall, setIsSnippetSmall] = useState(false)
    const [isCollapsed, setIsCollapsed] = useState(false)

    async function handleGetComments() {
        setIsLoading(true)
        try {
            await getCommentsById(props.id, page, 2).then(value => {
                setComments(value.data.items);
                setMaxPage(value.data.totalPages)
            });

        } catch (error) {
            setError("Kunne ikke hente kommentarer");
        }
        setIsLoading(false)
    }

    useEffect(() => {
        if (props.width != undefined) {
            const numericWidth = parseInt(props.width.replace("0px", "0"))
            // Less than 1000px
            if (numericWidth < 500) {
                setIsSnippetSmall(true)
            } else {
                setIsSnippetSmall(false)
            }
        }
    }, [props.width])

    useEffect(() => {
        if (isSnippetSmall || isSmallScreen) {
            setIsCollapsed(true);
        } else if (isSnippetSmall && isSmallScreen) {
            setIsCollapsed(true);
        } else {
            setIsCollapsed(false);
        }

    }, [isSnippetSmall, isSmallScreen])


    useEffect(() => {
        handleGetComments();
    }, [props.isVisible])


    return (
        <>
            {
                props.isVisible ?
                    <Box>
                        <Stack
                            direction={isCollapsed ? "column" : "row"}
                            alignItems="center"
                            justifyContent="stretch"
                            spacing={isCollapsed ? 1 : 1}

                            sx={{
                                width: "100%",
                                p: "16px",
                                flexDirection: isCollapsed ? "column" : "row",
                                backgroundColor: "secondary.main",
                                borderRadius: "8px"
                            }}
                        >
                            {comments ? comments.length === 0 ?
                                    <Box sx={{flexGrow: 1, flexBasis: '0'}}>
                                        <Typography>Midlertidig ingen kommentarer.</Typography>
                                    </Box>
                                    :
                                    comments.map((comment, index) => {
                                        return (
                                            <Box key={index}
                                                 sx={{
                                                     flexBasis: isCollapsed ? null : '0',
                                                     flexGrow: 1,
                                                     overflow: "hidden",
                                                     mb: isCollapsed ? null : "4px"
                                                 }}>
                                                <SmallCommentSnippet comment={comment}/>
                                            </Box>
                                        )
                                    })
                                :
                                null
                            }

                        </Stack>
                        {comments ? comments.length != 0 ?
                            <Box
                                display="flex" justifyContent="center" alignItems="center"
                                sx={{
                                    borderRadius: '12px'

                                }}>
                                <Link sx={{p: '4px', ":hover": {cursor: "pointer"}}}
                                      onClick={() => navigate(PATH.FEEDBACK.GET + '/' + props.id)}>Vis
                                    flere kommentarer</Link>
                                {error && <Alert onClose={() => {
                                    setError("")
                                }} variant="filled" sx={{marginBottom: 1, borderRadius: 0}}
                                                 severity="error">{error}</Alert>}
                            </Box>
                            : null : null
                        }
                    </Box>
                    : null}
        </>

    )
}


export default PreviewCommentSnippets;