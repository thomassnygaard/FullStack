import {Button, CircularProgress, TextField} from "@mui/material";
import Box from "@mui/material/Box";
import React, {useEffect, useState} from "react";
import {object, string, TypeOf} from "zod";
import {SubmitHandler, useForm} from "react-hook-form";
import {zodResolver} from "@hookform/resolvers/zod";
import {createComment} from "../../services/commentmanager.service";


type Props = {
    show: boolean
    id: string
    userId:string
    onCommentSubmit: () => void
}

// Schema that includes all errors for different inputs.
const commentSchema = object({
    text: string().min(6, 'Du må skrive litt til.').max(250, 'Kommentarer kan ikke inneholde mer en 250 tegn.'),
})

type CommentInput = TypeOf<typeof commentSchema>

const CommentForm = (props: Props) => {
    const [Text, setText] = useState<string | undefined>(undefined);
    const [error, setError] = useState<string | undefined>(undefined);
    const [isLoading, setIsLoading] = useState(false);
    const [ReferenceId, setReferenceId] = useState<string | undefined>(undefined)
    const [ReferenceUserId, setReferencUserId] = useState<string | undefined>(undefined)

    const methods = useForm<CommentInput>({
        resolver: zodResolver(commentSchema),
    });

    const {
        register,
        formState: {errors, isSubmitSuccessful},
        reset,
        handleSubmit,
    } = methods;

    const handleCreateComment = async () => {
        console.log("TEST")
        if (isSubmitSuccessful) {
            setIsLoading(true);
            try {

                const result = await createComment(
                    {
                        ReferenceId,
                        ReferenceUserId,
                        Text
                    }
                )
                if (result.succeeded) {
                    props.onCommentSubmit();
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

    const onSubmitHandler: SubmitHandler<CommentInput> = (values: any) => {
        setText(values['text']);
        setReferenceId(props.id)
        setReferencUserId(props.userId)
    }
    useEffect(() => {
        if (isSubmitSuccessful) {
            handleCreateComment();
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
                            label="Kommentar"
                            autoFocus
                            error={!!errors['text']}
                            helperText={errors['text'] ? errors['text'].message : ''}
                            {...register('text')}
                        />
                        <Button type="submit"
                                sx={{borderRadius: 2, ":hover": {backgroundColor: 'tertiary.main'}}}> {isLoading ?
                            <CircularProgress size={20} color='primary'/> : "Legg til"}</Button>
                    </Box>
                    :
                    null
            }
        </>
    );
}

export default CommentForm;