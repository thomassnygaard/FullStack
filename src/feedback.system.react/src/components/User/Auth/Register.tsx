import React, {useEffect, useState} from "react";
import {
    Alert,
    Button,
    CircularProgress,
    Grid,
    TextField
} from "@mui/material";
import Box from "@mui/material/Box";
import {Link} from "react-router-dom";
import {object, string, TypeOf} from "zod";
import {SubmitHandler, useForm} from "react-hook-form";
import {zodResolver} from "@hookform/resolvers/zod";

// Local imports
import Register_Success from "./Register_Success";
import {PATH} from "../../../constants/paths";
import {registerUser} from "../../../services/auth.service";

// Schema that includes all errors for different inputs.
const registerSchema = object({
    email: string().min(1, 'E-post addresse kreves.').email('E-post addresse ikke godkjent.'),
    description: string().min(1, 'Jobb tittel kreves.'),
    firstName: string().min(1, 'Fornavn kreves.'),
    lastName: string().min(1, 'Etternavn kreves.'),
    password: string().min(1, 'Passord kreves.').min(6, 'Passordet må inneholde minst 6 tegn.').max(32, 'Passordet må ikke være lengre enn 32 tegn.'),
    passwordConfirm: string().min(1, 'Du må bekrefte passordet.'),
}).refine((data) => data.password == data.passwordConfirm, {
    path: ['passwordConfirm'],
    message: 'Passordene sammensvarer ikke.'
})

type RegisterInput = TypeOf<typeof registerSchema>;


const Register = () => {
    //Getters and setters
    const [email, setEmail] = useState<string | undefined>(undefined);
    const [password, setPassword] = useState<string | undefined>(undefined);
    const [confirmPassword, setConfirmPassword] = useState<string | undefined>(undefined);
    const [firstname, setFirstName] = useState<string | undefined>(undefined);
    const [lastname, setLastName] = useState<string | undefined>(undefined);
    const [description, setDescription] = useState<string | undefined>(undefined);
    const [isLoading, setIsLoading] = useState(false);
    const [succeeded, setSucceeded] = useState(false);
    const [error, setError] = useState<string | undefined>(undefined);


    // This function handles the register if form is validated.
    const handleRegister = async () => {
        console.log('HANDLING REGISTER')
        if (isSubmitSuccessful) {
            console.log('FORM VALIDATED')
            setIsLoading(true);
            if (password == confirmPassword) {
                try {
                    const result = await registerUser({
                        email,
                        firstname,
                        lastname,
                        description,
                        password,
                    });
                    if (result.succeeded) {
                        console.log('REGISTER SUCCESSFUL')
                        setSucceeded(true)
                    } else {
                        setError('Registreringen feilet.')
                    }


                } catch (error) {
                    console.error(error);
                    setError('Serveren er midlertidig nede.')
                }
            }

            setIsLoading(false)
        }
    };

    const {
        register,
        formState: {errors, isSubmitSuccessful},
        reset,
        handleSubmit,
    } = useForm<RegisterInput>({
        resolver: zodResolver(registerSchema),
    });

    const onSubmitHandler: SubmitHandler<RegisterInput> = (values: any) => {
        setEmail(values['email']);
        setFirstName(values['firstName']);
        setLastName(values['lastName']);
        setPassword(values['password']);
        setConfirmPassword(values['passwordConfirm']);
        setDescription(values['description']);
    }

    useEffect(() => {
        if (isSubmitSuccessful) {
            handleRegister();
        }
    }, [isSubmitSuccessful]);


    return (
        <div>
            {succeeded ? (
                <Register_Success firstname={firstname} lastname={lastname}/>
            ) : (
                <Box component="form" onSubmit={handleSubmit(onSubmitHandler)} noValidate sx={{mt: 1}}>
                    <TextField
                        margin="normal"
                        required
                        fullWidth
                        type='email'
                        label="E-post Adresse"
                        autoFocus
                        sx={{borderRadius: 0}}
                        error={!!errors['email']}
                        helperText={errors['email'] ? errors['email'].message : ''}
                        {...register('email')}
                    />
                    <Grid container spacing={2}>
                        <Grid item xs={6}>
                            <TextField
                                margin="normal"
                                required
                                fullWidth
                                label="Fornavn"
                                error={!!errors['firstName']}
                                helperText={errors['firstName'] ? errors['firstName'].message : ''}
                                {...register('firstName')}
                            />
                        </Grid>
                        <Grid item xs={6}>
                            <TextField
                                margin="normal"
                                required
                                fullWidth
                                label="Etternavn"
                                error={!!errors['lastName']}
                                helperText={errors['lastName'] ? errors['lastName'].message : ''}
                                {...register('lastName')}
                            />
                        </Grid>
                    </Grid>
                    <TextField
                        margin="normal"
                        required
                        fullWidth
                        label="Jobb tittel"
                        error={!!errors['description']}
                        helperText={errors['description'] ? errors['description'].message : ''}
                        {...register('description')}
                    />
                    <TextField
                        margin="normal"
                        required
                        fullWidth
                        label="Passord"
                        type="password"
                        error={!!errors['password']}
                        helperText={errors['password'] ? errors['password'].message : ''}
                        {...register('password')}
                    />
                    <TextField
                        margin="normal"
                        required
                        fullWidth
                        label="Bekreft Passord"
                        type="password"
                        error={!!errors['passwordConfirm']}
                        helperText={errors['passwordConfirm'] ? errors['passwordConfirm'].message : ''}
                        {...register('passwordConfirm')}
                    />
                    <Button
                        type="submit"
                        fullWidth
                        variant="contained"
                        sx={{
                            mt: 3,
                            mb: 2,
                            backgroundColor: 'secondary.dark',
                            color: 'primary.dark',
                            ':hover': {backgroundColor: 'primary.main'}
                        }}
                    >
                        {isLoading ? <CircularProgress color='primary'/> : "Registrer"}
                    </Button>
                    {error && <Alert onClose={() => {
                        setError("")
                    }} variant="filled" sx={{marginBottom: 1, borderRadius: 0}} severity="error">{error}</Alert>}
                    <Grid container>
                        <Grid item xs>
                            <Link to={PATH.LOGIN}>Logg inn her.</Link>
                        </Grid>
                    </Grid>
                </Box>
            )}
        </div>

    )
};

export default Register;
