import {useState} from "react";

interface UserInfo {
    firstName: string,
    lastName: string,
    email: string,
    description: string,
    role: string
    id: string
}

export default function useUser() {
    // Gets the token from storage
    const getUser = (): UserInfo => {
        // sessionStorage or localStorage.
        const tokenString: any = sessionStorage.getItem("accessToken");
        return JSON.parse(tokenString);
    };

    // Gets user information
    const [user] = useState<UserInfo>(getUser());

    return {
        user
    };
}