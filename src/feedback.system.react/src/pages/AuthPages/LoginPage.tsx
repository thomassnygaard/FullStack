import React from "react";

// Local imports
import AuthPagesLayout from "../layouts/AuthPagesLayout";
import Login from "../../components/User/Auth/Login";
import {PATH} from "../../constants/paths";

const LoginPage = () => {
    return (

        <AuthPagesLayout>
            <Login redirect_path={PATH.DEFAULT}/>
        </AuthPagesLayout>
    );
};

export default LoginPage;