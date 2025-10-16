import React from "react";

// Local imports
import useToken from "../shared/hooks/useToken";

type Props = {
    outlet: JSX.Element
}

// This route checks if user is authenticated, if not, user can authenticate.
const AuthRoute = ({outlet}: Props) => {
    const {token} = useToken()

    if (!token) {
        return outlet;
    } else {
        return null;
    }
}

export default AuthRoute;