import {
    Box,
    Button, Chip, CircularProgress,
    Dialog,
    DialogActions,
    DialogContent,
    DialogContentText,
    DialogTitle, FormControl, FormHelperText, InputLabel, MenuItem, Select,
    Typography
} from "@mui/material";
import React, {useEffect, useState} from "react";
import {Feedback, publishFeedbackToAzureDevOps} from "../../services/feedbackmanager.service";
import {SubmitHandler, useForm} from "react-hook-form";
import {zodResolver} from "@hookform/resolvers/zod";
import {boolean, object, string, TypeOf} from "zod";
import {COLOR} from "../../constants/colors";
import {Statuses} from "../../constants/statuses";
import {Done, ErrorOutline, Verified} from "@mui/icons-material";
import {setFeedbackStatusById} from "../../services/feedbackmoderation.service";

// Schema that includes all errors for different inputs.
const statusSchema = object({
    status: string().min(1, "Du må velge et element fra listen."),
})

type StatusInput = TypeOf<typeof statusSchema>

type StatusSelectItem = {
    key: string,
    name: string,
}

const StatusSelectItemList: StatusSelectItem[] = [
    {
        key: 'Pending',
        name: 'Ventende',
    },
    {
        key: 'In progress',
        name: 'Under behandling',
    },
    {
        key: 'Completed',
        name: 'Ferdig'
    }
]


type Props = {
    feedback: Feedback
    onStatusSubmit: () => void

    onPublishSubmit: () => void
    statusUpdated: boolean

    published: boolean
}

const StatusChangeDialog = (props: Props) => {
    const [open, setOpen] = React.useState(false);
    const [status, setStatus] = useState<string | undefined>(undefined);
    const [isLoading, setIsLoading] = useState(false)
    const [publishLoading, setPublishLoading] = useState(false)
    const [publish, setPublish] = useState(false);
    const [published, setPublished] = useState(false);
    const [feedback, setFeedback] = useState<Feedback>();
    const [isSubmitted, setIsSubmitted] = useState(false)
    const [error, setError] = useState<string | undefined>();

    async function handlePublishFeedback() {
        setPublishLoading(true)
        try {
            const result = await publishFeedbackToAzureDevOps(
                props.feedback.id,
            )
            if(result.succeeded) {
                setPublished(true);
            }
        } catch (error) {
            console.log(error)
            setError("Failed to publish feedback to dev ops");
        }
        setPublishLoading(false)
    }


    async function handleSetStatus() {
        setIsLoading(true)
        try {
            if (status != undefined) {
                await setFeedbackStatusById(
                    {
                        id: props.feedback.id,
                        status: status
                    }
                ).then((value) => !value.succeeded ? setError(value.error ? value.error.display : "Kunne ikke oppdatere status.") : props.onStatusSubmit());
            }

        } catch (error) {
            setError("Failed to update status");
            console.log(error)
        }
        setIsLoading(false)
    }

    const handleClickOpen = () => {
        setOpen(true);
    };

    useEffect(() => {
        if(props.feedback != null) {
            setFeedback(props.feedback)
        }
    }, [props.feedback])

    const handleClose = () => {
        if(props.statusUpdated) {
            props.onStatusSubmit();
        }
        if(published) {
            props.onPublishSubmit();
        }
        reset();
        setPublished(false);
        setIsSubmitted(false);
        setOpen(false);

    };

    const methods = useForm<StatusInput>({
        resolver: zodResolver(statusSchema),
    });

    const {
        register,
        formState: {errors, isSubmitSuccessful},
        reset,
        handleSubmit,
    } = methods;

    const onSubmitHandler: SubmitHandler<StatusInput> = (values: any) => {
        setStatus(values['status']);
    }



    useEffect(() => {
        if (isSubmitSuccessful) {
            setIsSubmitted(true);
            handleSetStatus();
            reset();
        }
    }, [isSubmitSuccessful]);


    return (
        <Box>
            <Button sx={{borderRadius: 2, ":hover": {backgroundColor: 'tertiary.main'}}} onClick={handleClickOpen}>
                Endre status
            </Button>
            <Dialog open={open} onClose={handleClose}>
                <DialogTitle sx={{  display: '-webkit-box',
                    WebkitBoxOrient: 'vertical',
                    WebkitLineClamp: 2,
                    wordBreak: 'break-all',
                    flexGrow: 1,
                    overflow:'hidden'}}>Status-endring</DialogTitle>
                <DialogContent>

                    <DialogContentText color="lightgray" fontSize={15}>Id: {props.feedback.id}</DialogContentText>
                       {published || (feedback ? feedback.published : null) ? null : <Button sx={{borderRadius: '4px', width:'100%' ,":hover":{backgroundColor:'primary.dark'}}} onClick={handlePublishFeedback}>{publishLoading ? <CircularProgress/> : `Send til Azure DevOps`}</Button>}
                       {published ? <Chip sx={{backgroundColor:'primary', width:'100%'}} label={"Sendt til Azure DevOps"} icon={<Done/>}/> : null}
                    {isSubmitted ?
                        <Box display="flex" justifyContent="center">
                            {isLoading ?
                                <CircularProgress/>
                                :
                                props.statusUpdated ?
                                    <Box display="flex" justifyContent="center" alignItems="center" flexDirection="column">
                                        <Verified sx={{p:'16px' , fontSize: 100}}/>
                                        <Typography>Status endret!</Typography>
                                    </Box>
                                    : error ?
                                        <Box display="flex" justifyContent="center" alignItems="center" flexDirection="column">
                                            <ErrorOutline sx={{p:'16px' , fontSize: 100}}/>
                                            <Typography>Kunne ikke endre status.</Typography>
                                        </Box>
                                    : null
                            }
                        </Box>
                        :
                        <Box className="status-form">
                            <DialogContentText>
                                Her kan du endre status på en tilbakemelding.
                            </DialogContentText>
                            <Box component="form" onSubmit={handleSubmit(onSubmitHandler)} display='grid' noValidate>
                                <FormControl sx={{mt: '16px', mb: '8px'}} fullWidth>
                                    <InputLabel id='status-label'>Status</InputLabel>
                                    <Select
                                        labelId='status-label'
                                        fullWidth
                                        label="Status"
                                        {...register('status')}
                                        error={!!errors['status']}
                                        defaultValue={StatusSelectItemList[0].key}
                                    >
                                        {StatusSelectItemList.map((status, index) => (

                                            <MenuItem key={index} value={status.key}>{status.name}</MenuItem>

                                        ))}
                                    </Select>
                                    <FormHelperText
                                        sx={{color: COLOR.ERROR}}>{errors['status'] ? errors['status'].message : ''}</FormHelperText>
                                </FormControl>
                                <Button type="submit" sx={{
                                    borderRadius: 2,
                                    ":hover": {backgroundColor: 'tertiary.main'}
                                }}>Fullfør</Button>
                            </Box>
                        </Box>
                    }
                </DialogContent>
                <DialogActions>
                    <Button sx={{borderRadius: 2, ":hover": {backgroundColor: 'tertiary.main'}}}
                            onClick={handleClose}>Lukk</Button>
                </DialogActions>
            </Dialog>
        </Box>
    );
}

export default StatusChangeDialog;