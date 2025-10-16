import React from "react";
import Box from "@mui/material/Box";
import Typography from "@mui/material/Typography";
import {Link} from "react-router-dom";
import {PATH} from "../../../constants/paths";
import {capitalizeFirst} from "../../../utils/stringUtils";

type Props = {
    firstname: string | undefined,
    lastname: string | undefined,
}

const Register_Success = (props: Props) => {
    return (
        <Box
            display='flex'
            flexDirection='column'
            alignItems='center'
            sx={{pt: '16px'}}
        >
            <Typography mb={2} component="h1" variant="h4" sx={{color: 'secondary.dark'}} fontWeight="bold">
                Registrert!
            </Typography>
            {props.firstname && props.lastname ? <Typography mb={2} component="h1" variant="h6"
                                                             sx={{color: 'primary.main'}}>Hei {capitalizeFirst(props.firstname)} {capitalizeFirst(props.lastname)},
                    du har nå registrert en bruker hos oss. Klikk på lenken under for å logge inn.</Typography>
                : null}
            <Link to={PATH.LOGIN}>Logg inn her.</Link>
        </Box>
    );
};

export default Register_Success;