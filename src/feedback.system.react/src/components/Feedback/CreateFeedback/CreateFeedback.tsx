import React, {useEffect, useState} from "react";
import {useNavigate} from "react-router-dom";
import {
    Alert,
    Button,
    CircularProgress,
    FormControl,
    FormHelperText,
    InputLabel,
    MenuItem,
    Select,
    TextField, Typography
} from "@mui/material";
import Box from "@mui/material/Box";
import {object, string, TypeOf} from "zod";
import {SubmitHandler, useForm} from "react-hook-form";
import {zodResolver} from "@hookform/resolvers/zod";
import ReactQuill from "react-quill";
import 'react-quill/dist/quill.snow.css';
import {Delta as TypeDelta, Sources} from 'quill';
import "./CreateFeedback.css"


// Local imports
import {createFeedback, Feedback} from "../../../services/feedbackmanager.service";
import {COLOR} from "../../../constants/colors";
import FeedbackComponentLayout from "../FeedbackComponentLayout";
import useUser from "../../../shared/hooks/useUser";
import {watch} from "fs";
import ImageUploader from "../../Image/ImageUploader";
import {Verified, VerifiedOutlined} from "@mui/icons-material";
import CategorySelect from "../Select/CategorySelect";

// Schema that includes all errors for different inputs.
const feedbackSchema = object({
    title: string().min(5, 'Tittel kreves.'),
    text: string().min(50, "Du må skrive litt mer."),
    type: string().min(1, "Du må velge et element fra listen."),
})

type FeedbackInput = TypeOf<typeof feedbackSchema>

type Props = {
    redirect_path: string
}

type TypeSelectItem = {
    key: string,
    name: string,
}

const TypeSelectItemList: TypeSelectItem[] = [
    {
        key: 'general',
        name: 'Generell',
    },
    {
        key: 'functionality',
        name: 'Funksjonalitet',
    },
    {
        key: 'issue',
        name: 'Feilsituasjon'
    }
]


const toolbarOptions = [
    [{'header': [false, 4, 5]}],
    ['bold', 'italic', 'underline', 'strike'],
    [{'list': 'ordered'}, {'list': 'bullet'}],
    [{'align': []}],
];



const CreateFeedback: React.FC<Props> = ({redirect_path}: Props) => {
    // Getters and setters
    const [title, setTitle] = useState<string | undefined>(undefined);
    const [referenceId, setReferenceId] = useState<string>()
    const [text, setText] = useState<string | undefined>(undefined);
    const [editorText, setEditorText] = useState<string>('');
    const [feedback, setFeedback] = useState<Feedback>();
    const [type, setType] = useState<string | undefined>(undefined)
    const [error, setError] = useState<string | undefined>(undefined);
    const [isLoading, setIsLoading] = useState(false);
    const navigate = useNavigate();
    const {user} = useUser();
    const [isFocused, setIsFocused] = useState(false);
    const [feedbackCreated, setFeedbackCreated] = useState(false);
    const [imageSubmitted, setImageSubmitted] = useState(false);
    const [uploadImages, setUploadImages] = useState(false);
    const [categoryId, setCategoryId] = useState<string>("");

    const handleImageSubmitted = () => {
        setImageSubmitted(true);
    }

    const handleFocus = () => {
        setIsFocused(true);
    };

    const handleBlur = () => {
        setIsFocused(false);
    };

    const handleFeedbackCreated = () => {
        setFeedbackCreated(true)
    }

    const handleCategoryIdChange = (category : string ) => {
        setCategoryId(category);
    }

    // This function handles the feedback create if form is validated.
    const handleCreateFeedback = async () => {
        if (isSubmitSuccessful) {
            setIsLoading(true);
            try {
                const id = crypto.randomUUID();
                const result = await createFeedback({
                    id,
                    title,
                    text,
                    type,
                    categoryId
                });
                if(result.succeeded) {
                    setReferenceId(id);
                    setUploadImages(true);
                    handleFeedbackCreated();
                }
            } catch (error) {
                console.error(error);
                setError('Sjekk at det du skrev inn var riktig. Kan også være server feil.')
            }
            setIsLoading(false);
        }
    };

    const methods = useForm<FeedbackInput>({
        resolver: zodResolver(feedbackSchema),
    });

    useEffect(() => {
        if(feedback) {
            setReferenceId(feedback.id)
        }

    }, [feedback])

    const {
        register,
        formState: {errors, isSubmitSuccessful},
        reset,
        setValue,
        handleSubmit,
    } = methods;

    const onSubmitHandler: SubmitHandler<FeedbackInput> = (values: any) => {
        setTitle(values['title']);
        setText(values['text']);
        setType(values['type']);
    }

    useEffect(() => {
        if (isSubmitSuccessful) {
            handleCreateFeedback();
            reset();
        }
    }, [isSubmitSuccessful]);

    useEffect(() => {
        if (imageSubmitted && feedbackCreated) {
            // Navigate if image was also successfully submitted.
            navigate(redirect_path);
        }
    }, [imageSubmitted])

    // Used for registering content from ReactQuill, and for updating errors.
    const onEditorChange = (value: string, delta: TypeDelta, source: Sources, editor: ReactQuill.UnprivilegedEditor) => {
        // Includes HTML tags
        setEditorText(value);

        // Removes HTML tags from value
        const parser = new DOMParser();
        const doc = parser.parseFromString(value, 'text/html');
        const cleanHtml = doc.documentElement.textContent;

        if (cleanHtml) {
            const validation = feedbackSchema.pick({text: true}).partial().safeParse({text: cleanHtml});
            setValue("text", value);
            if (validation.success) {
                delete errors['text']
            } else {
                if (validation.error) {
                    const [error] = validation.error.errors;
                    errors['text'] = {
                        type: error.code,
                        message: error.message,
                    };
                }
            }
        }
    };


    return (
        <FeedbackComponentLayout
            Header={<Typography>Opprettelse av tilbakemelding</Typography>}
            Main={

                <Box component="form" onSubmit={handleSubmit(onSubmitHandler)} display='grid' noValidate>
                    <FormControl sx={{mt: '16px', mb: '8px'}} fullWidth>
                        <InputLabel id='type-label'>Type</InputLabel>
                        <Select
                            labelId='type-label'
                            fullWidth
                            required
                            label="Type"
                            {...register('type')}
                            error={!!errors['type']}
                            defaultValue={TypeSelectItemList[0].key}
                        >
                            {TypeSelectItemList.map((type, index) => (

                                <MenuItem key={index} value={type.key}>{type.name}</MenuItem>

                            ))}
                        </Select>
                        <FormHelperText
                            sx={{color: COLOR.ERROR}}>{errors['type'] ? errors['type'].message : ''}</FormHelperText>
                    </FormControl>
                    <Box sx={{pt: '8px', pb:'4px'}}>
                        <CategorySelect categorySelected={handleCategoryIdChange}/>
                    </Box>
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
                    <FormControl sx={{pt: '16px'}} error={!!errors['text']}>
                        <Typography color={errors['text'] ? COLOR.ERROR : isFocused ? COLOR.PRIMARY_MAIN : ""}
                                    sx={{pb: '16px'}}>Tilbakemelding:</Typography>
                        <ReactQuill
                            style={{
                                boxShadow: errors['text'] ? "0 0 0 1px " + COLOR.ERROR : isFocused ? "0 0 0 1px " + COLOR.PRIMARY_MAIN : "none"
                            }}
                            onBlur={handleBlur}
                            onFocus={handleFocus}
                            value={editorText}
                            modules={{toolbar: toolbarOptions}}
                            onChange={onEditorChange}
                        />
                        <FormHelperText
                            sx={{color: COLOR.ERROR}}>{errors['text'] ? errors['text'].message : ''}</FormHelperText>
                    </FormControl>
                    {feedbackCreated ?
                        <Box display="flex" flexDirection="row" justifyContent="center" columnGap={1} sx={{p: '16px'}}>
                            <Typography sx={{color: 'primary.main'}}>Tilbakemelding sendt inn.</Typography>
                            <Verified sx={{color: 'primary.main'}}/>
                        </Box>
                        : null}
                    <Box>
                        <Typography sx={{mb: '8px', mt: '8px'}}>Legg til bilder her (Valgfritt)</Typography>
                        <ImageUploader upload={uploadImages} referenceId={referenceId ? referenceId : ""} onSubmit={handleImageSubmitted}/>
                    </Box>
                    <Button
                        type="submit"
                        fullWidth
                        variant="contained"
                        sx={{
                            mb: '8px',
                        }}
                    >
                        {isLoading ? <CircularProgress color='primary'/> : "Publiser tilbakemelding"}
                    </Button>
                    {error && <Alert onClose={() => {
                        setError("")
                    }} variant="filled" sx={{marginBottom: 1, borderRadius: 0}} severity="error">{error}</Alert>}
                </Box>
            }
            mainColor='secondary.main'
            sidePadding='10%'
            rounded={true}
            sideContentPadding="16px"
        />
    );
};


export default CreateFeedback;