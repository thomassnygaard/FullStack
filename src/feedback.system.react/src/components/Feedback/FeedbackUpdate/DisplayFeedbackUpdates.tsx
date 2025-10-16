import {
    Alert,
    Box,
    Button, CircularProgress,
    Step,
    StepConnector,
    StepContent,
    StepLabel,
    Stepper,
    Typography
} from "@mui/material";
import {useEffect, useState} from "react";
import React from "react";
import {getUpdatesByFeedbackId, UpdateItem} from "../../../services/feedbackmanager.service";
import UserAvatar from "../../User/UserAvatar";
import DateFormatted from "../../../shared/components/DateFormatted";

type Props = {
    feedbackId: string
    updated: boolean

}

const DisplayFeedbackUpdates = (props: Props) => {
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState<string | undefined>();
    const [updates, setUpdates] = useState<UpdateItem[]>([]);
    const [maxPage, setMaxPage] = useState(1);
    const [totalCount, setTotalCount] = useState(0)
    const [page, setPage] = useState(1);

    async function handleGetUpdates() {
        setIsLoading(true)
        try {
            await getUpdatesByFeedbackId(props.feedbackId, page, 3).then(value => {
                updates.length == 0 ? setUpdates(value.data.items) : handleMoreUpdates(value.data.items)
                setMaxPage(value.data.totalPages);
                setTotalCount(value.data.totalCount);
            });
        } catch (error) {
            console.log(error)
            setError("Kunne ikke hente tilbakemeldingsoppdateringer.");
        }
        setIsLoading(false)
    }

    // Add a new update item to the array
    const addUpdateItem = (newItem: UpdateItem) => {
        setUpdates(prevUpdates => [newItem]);
    };

    const handleMoreUpdates = (items: UpdateItem[]) => {
        setUpdates(prevUpdates => [...prevUpdates, ...items]);
    };

    const handleNextPage = () => {
        if (page <= maxPage) {
            setPage(page + 1);
        }
    }

    useEffect(() => {
        handleGetUpdates();

    }, [page])

    useEffect(() => {
        setUpdates([])
        setPage(1)

        handleGetUpdates();
    }, [props.updated])


    useEffect(() => {
        handleGetUpdates();
    }, [props.feedbackId])

    const handleChangePage = async (
        event: any | null,
        newPage: number,
    ) => {
        await setPage(newPage);
    };

    return (
        <Box sx={{p: '16px'}}>
            <Typography sx={{mb: '5px'}}>Antall hendelser: {totalCount}</Typography>
            {updates ?
                <Stepper orientation="vertical" connector={<StepConnector sx={{pl: '16px'}}/>}>
                    {updates.map((step, index) => (
                        <Step key={step.id} sx={{backgroundColor: 'secondary.main', p: '16px', borderRadius: 4}}>
                            <StepLabel
                            >
                                {step.title }
                            </StepLabel>
                            {/** TransitionProps in : true is needed to always show step content **/}
                            <StepContent TransitionProps={{in: true}}>
                                <Box justifyContent="space-between" flexDirection="row" display="flex">
                                    <Box justifyContent="flex-start" flexDirection="column" display="flex">

                                    <Typography sx={{
                                        wordBreak: 'break-all',
                                        whiteSpace: 'normal',
                                        maxHeight: '100%',
                                        overflow: 'hidden'
                                    }}>{step.text}</Typography>
                                    <DateFormatted date={step.atCreated} color={'secondary.dark'}/>
                                    </Box>
                                    <UserAvatar userId={step.userId} showText={true} isSmall={true}/>
                                </Box>
                            </StepContent>
                        </Step>
                    ))}
                </Stepper>
                :
                null
            }
            <Box display="flex" justifyContent="center"
                 sx={{padding: '16px', backgroundColor: 'secondary.main', borderRadius: '8px', mt: '16px'}}>
                {maxPage <= page ? null :
                    <Button disabled={maxPage <= page}
                            type="submit"
                            onClick={() => {
                                isLoading ? null : handleNextPage()
                            }}
                            sx={{borderRadius: 2, ":hover": {backgroundColor: 'tertiary.main'}}}> {isLoading ?
                        <CircularProgress size={20} color='primary'/> : "Vis flere hendelser"}</Button>
                }
                {error && <Alert onClose={() => {
                    setError("")
                }} variant="filled" sx={{marginBottom: 1, borderRadius: 0}} severity="error">{error}</Alert>}
            </Box>
        </Box>
    );
}

export default DisplayFeedbackUpdates;