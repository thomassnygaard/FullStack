import React, {ReactNode} from "react";
import Typography from "@mui/material/Typography";
import {Box, Container, Divider, ThemeProvider} from "@mui/material";

// Local imports
import './AuthPagesLayout.css'
import authTheme from "../../themes/authTheme";

type Props = {
    children: ReactNode;
}

const AuthPagesLayout = (props: Props) => {
    const {children} = props;

    return (
        <ThemeProvider theme={authTheme}>
            <div className="auth-wrapper">
                <Container component="main" sx={{
                    backgroundColor: 'primary.dark',
                    marginTop: 10,
                    paddingBottom: 5,
                    paddingTop: 5

                }} maxWidth="xs">
                    <Box
                        sx={{
                            display: 'flex',
                            flexDirection: 'column',
                            alignItems: 'center',
                        }}
                    >
                        <Typography component="h1" variant="h4" sx={{color: 'secondary.dark'}} fontWeight="bold">
                            Asplan Viak
                        </Typography>
                        <Typography component="h1" variant="h6" sx={{color: 'secondary.dark'}}>
                            Employee Feedback System
                        </Typography>
                        <Divider sx={{width: '100%', pt: '16px'}} orientation={'horizontal'}/>

                        {children}
                    </Box>
                </Container>
            </div>
        </ThemeProvider>
    );
}

export default AuthPagesLayout;