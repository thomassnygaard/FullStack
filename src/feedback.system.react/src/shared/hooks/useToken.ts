import {useState} from "react";
import axios from "axios";

export type TokenData = {
    accessToken: string;
}

export default function useToken() {
    // Gets the token from storage
    const getToken = (): string | null => {
        // sessionStorage or localStorage.
        const tokenString: any = sessionStorage.getItem("accessToken");
        const userToken: TokenData = JSON.parse(tokenString);
        if (userToken) {
            if (userToken.accessToken) {
                axios.defaults.headers.common['Authorization'] = `Bearer ${userToken.accessToken}`;
            }
        }
        return userToken && userToken.accessToken
    };

    // On configuration, it sets token based on getToken().
    const [token, setToken] = useState<string | null>(getToken());

    // Saves a token to storage.
    const saveToken = (userToken: TokenData): void => {
        // sessionStorage or localStorage
        sessionStorage.setItem("accessToken", JSON.stringify(userToken));
        axios.defaults.headers.common['Authorization'] = `Bearer ${userToken.accessToken}`
        setToken(userToken.accessToken);
    };

    // Removes the token from storage, acts like logout.
    const removeToken = () => {
        // sessionStorage or localstorage
        sessionStorage.removeItem("accessToken");
        delete axios.defaults.headers.common['Authorization']
        setToken(null);
    }


    return {
        setToken: saveToken,
        logout: removeToken,
        token,
    };
}