import React, {useEffect, useState} from "react";
import {
    Alert,
    Box,
    Button,
    Dialog, DialogActions,
    DialogContent,
    DialogTitle, TextField,
} from "@mui/material";
import {SubmitHandler, useForm} from "react-hook-form";
import {zodResolver} from "@hookform/resolvers/zod";
import {boolean, object, string, TypeOf} from "zod";
import {setFeedbackStatusById} from "../../../services/feedbackmoderation.service";
import {createCategory} from "../../../services/feedbackmanager.service";


// Schema that includes all errors for different inputs.
const categorySchema = object({
    category: string().min(7, "Må inneholde minst 7 bokstaver."),
})

type CategoryInput = TypeOf<typeof categorySchema>

type Props = {
    onCategorySubmit: () => void
}

const CategoryAddDialog = (props : Props) => {
    const [open, setOpen] = React.useState(false);
    const [value, setValue] = useState<string | undefined>(undefined);
    const [isLoading, setIsLoading] = useState(false)
    const [isSubmitted, setIsSubmitted] = useState(false)
    const [error, setError] = useState<string | undefined>();

    async function handleAddCategory() {
        setIsLoading(true)
        try {
            if (value != undefined) {
                const id = crypto.randomUUID();
                await createCategory(
                    {
                        id,
                        value
                    }
                ).then((value) => !value.succeeded ? setError(value.error ? value.error.display : "Kunne ikke legge til kategori.") : props.onCategorySubmit());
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
    const handleClose = () => {
        setOpen(false);

    };

    const methods = useForm<CategoryInput>({
        resolver: zodResolver(categorySchema),
    });

    const {
        register,
        formState: {errors, isSubmitSuccessful},
        reset,
        handleSubmit,
    } = methods;

    const onSubmitHandler: SubmitHandler<CategoryInput> = (values: any) => {
        setValue(values['category']);
    }


    useEffect(() => {
        if (isSubmitSuccessful) {
            setIsSubmitted(true);
            handleAddCategory();
            reset();
        }
    }, [isSubmitSuccessful]);

    return (
        <Box sx={{width:'100%'}}>
            <Button fullWidth sx={{borderRadius: 2, ":hover": {backgroundColor: 'tertiary.main'}}} onClick={handleClickOpen}>
                Legg til
            </Button>
            <Dialog open={open} onClose={handleClose}>
                <DialogTitle sx={{
                    display: '-webkit-box',
                    WebkitBoxOrient: 'vertical',
                    WebkitLineClamp: 2,
                    wordBreak: 'break-all',
                    flexGrow: 1,
                    overflow: 'hidden'
                }}>Legg til kategori</DialogTitle>
                <DialogContent>

                    <Box component="form" onSubmit={handleSubmit(onSubmitHandler)} display='grid' noValidate>
                        <TextField
                            margin="normal"
                            required
                            fullWidth
                            label="Kategori"
                            error={!!errors['category']}
                            helperText={errors['category'] ? errors['category'].message : ''}
                            {...register('category')}
                        />
                        <Button type="submit" sx={{
                            borderRadius: 2,
                            ":hover": {backgroundColor: 'tertiary.main'}
                        }}>Fullfør</Button>
                        {error && <Alert  onClose={() => {
                            setError("")
                        }} variant="filled" sx={{marginBottom: 1, borderRadius: 0,mt:'8px'}} severity="error">{error}</Alert>}
                    </Box>

                </DialogContent>
                <DialogActions>
                    <Button sx={{borderRadius: 2, backgroundColor:'secondary.darker', ":hover": {backgroundColor: 'secondary.darker'}}}
                            onClick={handleClose}>Lukk</Button>
                </DialogActions>
            </Dialog>
        </Box>


    );
}

export default CategoryAddDialog;