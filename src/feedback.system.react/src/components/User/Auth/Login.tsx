import React, {useEffect, useState} from "react";
import {Link, useNavigate} from "react-router-dom";
import {Alert, Button, CircularProgress, Grid, TextField} from "@mui/material";
import Box from "@mui/material/Box";
import {object, string, TypeOf} from "zod";
import {SubmitHandler, useForm} from "react-hook-form";
import {zodResolver} from "@hookform/resolvers/zod";

// Local imports
import useToken from "../../../shared/hooks/useToken";
import {PATH} from "../../../constants/paths";
import {loginUser} from "../../../services/auth.service";
import {COLOR} from "../../../constants/colors";

// Schema that includes all errors for different inputs.
const loginSchema = object({
    email: string().min(1, 'E-post addresse kreves.').email('E-post addresse ikke godkjent.'),
    password: string().min(1, 'Passord kreves.').min(6, 'Passordet må inneholde minst 6 tegn.').max(32, 'Passordet må ikke være lengre enn 32 tegn.'),
})

type LoginInput = TypeOf<typeof loginSchema>


type Props = {
    redirect_path: string
}


const Login = ({redirect_path}: Props) => {
    // Getters and setters
    const [email, setEmail] = useState<string | undefined>(undefined);
    const [password, setPassword] = useState<string | undefined>(undefined);
    const [error, setError] = useState<string | undefined>(undefined);
    const [isLoading, setIsLoading] = useState(false);
    const navigate = useNavigate();
    const {setToken} = useToken();


    // This function handles the login if form is validated.
    const handleLogin = async () => {
        if (isSubmitSuccessful) {
            setIsLoading(true);
            try {
                const result = await loginUser({
                    email,
                    password,
                });
                console.log("werwerwr" + result.error)
                if (!result.error) {
                    await setToken(result.data);
                    navigate(redirect_path);
                }
                console.log(result)
                if (result.error != null) {

                    setError(result.error.display)
                }
            } catch (error) {
                console.error(error);
                setError('Sjekk at det du skrev inn var riktig. Kan også være server feil.')
            }
            setIsLoading(false);
        }
    };

    const methods = useForm<LoginInput>({
        resolver: zodResolver(loginSchema),
    });

    const {
        register,
        formState: {errors, isSubmitSuccessful},
        reset,
        handleSubmit,
    } = methods;

    const onSubmitHandler: SubmitHandler<LoginInput> = (values: any) => {
        setEmail(values['email']);
        setPassword(values['password']);
    }


    useEffect(() => {
        if (isSubmitSuccessful) {
            handleLogin();
            reset()
        }
    }, [isSubmitSuccessful]);

    return (
        <Box component="form" onSubmit={handleSubmit(onSubmitHandler)} noValidate sx={{mt: 1}}>
            <TextField
                margin="normal"
                required
                fullWidth
                label="E-post Adresse"
                autoFocus
                error={!!errors['email']}
                helperText={errors['email'] ? errors['email'].message : ''}
                {...register('email')}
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
                {isLoading ? <CircularProgress color='primary'/> : "Logg inn"}
            </Button>
            {error && <Alert onClose={() => {
                setError("")
            }} variant="filled" sx={{marginBottom: 1, borderRadius: 0}} severity="error">{error}</Alert>}
            <Grid container>
                <Grid item xs>
                    <Link to={PATH.REGISTER}>Registrer deg her.</Link>
                </Grid>
            </Grid>
        </Box>
    );
};

export default Login;