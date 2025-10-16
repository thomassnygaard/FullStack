import React, {useEffect} from "react";
import {CircularProgress} from "@mui/material";
import {useNavigate} from "react-router-dom";

//Local imports
import useToken from "../../shared/hooks/useToken";
import {PATH} from "../../constants/paths";

const LogoutPage = () => {
    const navigate = useNavigate();
    const {logout} = useToken();

    useEffect(() => {
        logout();
        navigate(PATH.LOGIN);
    }, [logout])

    return (
        <CircularProgress/>
    );

}

export default LogoutPage;