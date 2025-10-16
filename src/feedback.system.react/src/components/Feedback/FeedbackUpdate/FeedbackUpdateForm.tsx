import {Alert, Button, CircularProgress, Divider, Grid, TextField} from "@mui/material";
import Box from "@mui/material/Box";
import React, {useEffect, useState} from "react";
import {object, string, TypeOf} from "zod";
import {SubmitHandler, useForm} from "react-hook-form";
import {zodResolver} from "@hookform/resolvers/zod";
import {createUpdate} from "../../../services/feedbackmoderation.service";

type Props = {
    show: boolean
    feedbackId: string
    onUpdateSubmit: () => void
}

// Schema that includes all errors for different inputs.
const updateSchema = object({
    title: string().min(6, 'Du må skrive litt til.').max(40, 'Tittelen kan ikke inneholde mer en 40 tegn.'),
    text: string().min(6, 'Du må skrive litt til.').max(250, 'Teksten kan ikke inneholde mer en 250 tegn.'),
})

type UpdateInput = TypeOf<typeof updateSchema>

const FeedbackUpdateForm = (props: Props) => {
    const [Text, setText] = useState<string | undefined>(undefined);
    const [Title, setTitle] = useState<string | undefined>(undefined);
    const [error, setError] = useState<string | undefined>(undefined);
    const [submitted, setSubmitted] = useState(false);
    const [isLoading, setIsLoading] = useState(false);
    const [referenceId, setReferenceId] = useState<string>()
    const [imageSubmitted, setImageSubmitted] = useState(false);
    const [uploadImages, setUploadImages] = useState(false);
    const [updateId, setUpdateId] = useState<string>()

    const handleImageSubmitted = () => {
        setImageSubmitted(true);
    }

    const methods = useForm<UpdateInput>({
        resolver: zodResolver(updateSchema),
    });

    const {
        register,
        formState: {errors, isSubmitSuccessful},
        reset,
        handleSubmit,
    } = methods;

    const handleCreateUpdate = async () => {
        console.log("TEST")
        if (isSubmitSuccessful) {
            setIsLoading(true);
            try {
                const Id = crypto.randomUUID();
                const ReferenceId = referenceId;
                const result = await createUpdate(
                    {
                        Id,
                        ReferenceId,
                        Title,
                        Text
                    }
                )
                if (result.succeeded) {
                    props.onUpdateSubmit();
                    setSubmitted(true);
                    setUpdateId(Id);
                    setUploadImages(true);
                }
                if (result.error) {
                    setError(result.error.display)
                }
            } catch (error) {
                console.error(error);
                setError('Sjekk at det du skrev inn var riktig. Kan også være server feil.')
            }
            setIsLoading(false);
        }
    };

    const onSubmitHandler: SubmitHandler<UpdateInput> = (values: any) => {
        setTitle(values['title']);
        setText(values['text']);
        setReferenceId(props.feedbackId)
        console.log("TEST")
    }
    useEffect(() => {
        if (isSubmitSuccessful) {
            handleCreateUpdate();
            reset();
        }
    }, [isSubmitSuccessful]);

    return (
        <>
            {
                props.show ?
                    <Box component="form" onSubmit={handleSubmit(onSubmitHandler)} noValidate
                         sx={{mt: 1, backgroundColor: 'secondary.main', padding: '16px', borderRadius: '5px'}}>
                        <TextField
                            margin="normal"
                            required
                            fullWidth
                            label="Tittel"
                            autoFocus
                            error={!!errors['title']}
                            helperText={errors['title'] ? errors['title'].message : ''}
                            {...register('title')}
                        />
                        <TextField
                            margin="normal"
                            required
                            fullWidth
                            label="Beskrivelse"
                            autoFocus
                            error={!!errors['text']}
                            helperText={errors['text'] ? errors['text'].message : ''}
                            {...register('text')}
                        />
                        <Button type="submit"
                                sx={{borderRadius: 2, ":hover": {backgroundColor: 'tertiary.main'}}}> {isLoading ?
                            <CircularProgress size={20} color='primary'/> : "Legg til hendelse"}</Button>
                    </Box>
                    :
                    null
            }
        </>
    );
}

export default FeedbackUpdateForm;