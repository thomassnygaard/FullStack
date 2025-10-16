import React from "react";

// Local imports
import AuthPagesLayout from "../layouts/AuthPagesLayout";
import Register from "../../components/User/Auth/Register";

const RegisterPage = () => {
    return (
        <AuthPagesLayout>
            <Register/>
        </AuthPagesLayout>
    );
};

export default RegisterPage;