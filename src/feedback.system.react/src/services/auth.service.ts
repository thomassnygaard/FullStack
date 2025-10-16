// Local imports
import {URLS} from "../constants/urls";
import axios from "axios";
import {TokenData} from "../shared/hooks/useToken";
import {ErrorResponse} from "./service";

type LOGIN_ERROR_TYPE = 'user_does_not_exist' | 'bad_password'

function translateLoginError(type: LOGIN_ERROR_TYPE): string {
    switch (type) {
        case "user_does_not_exist":
            return 'Epost adressen du skrev inn finnes ikke.'
        case "bad_password":
            return 'Passordet er feil.'
        default:
            return 'Ukjent feil.'
    }
}

export interface LoginCredentials {
    email: string | undefined;
    password: string | undefined;
}

interface LoginResponse {
    data: TokenData,
    error?: ErrorResponse,
}


// Uses the given credentials by user and does a post request to the api to login user.
export const loginUser = async (credentials: LoginCredentials): Promise<LoginResponse> => {
    try {
        const response = await axios.post(URLS.AUTH.LOGIN, credentials);
        return {data: response.data};
    } catch (error: any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {data: {} as TokenData, error: errorResponse};
    }
}

export interface RegisterCredentials {
    email: string | undefined;
    firstname: string | undefined;
    lastname: string | undefined;
    description: string | undefined;
    password: string | undefined;
}


interface RegisterResponse {
    succeeded: boolean,
    error?: ErrorResponse,
}

export interface User {
    firstName: string
    lastName: string
    description: string
    role: string
    id: string
}

interface UserResponse {
    data: User,
    error?: ErrorResponse
}

// Uses the given credentials by user and does a post request to the api to register user.
export const registerUser = async (credentials: RegisterCredentials): Promise<RegisterResponse> => {
    try {
        await axios.post(URLS.AUTH.REGISTER, credentials);
        return {succeeded: true};
    } catch (error: any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {succeeded: false, error: errorResponse};
    }
}

export const getUserById = async (userId: string): Promise<UserResponse> => {
    try {
        const result = await axios.get(URLS.AUTH.GET, {params: {id: userId}});

        if (result.data != null) {
            let user: User;
            user = result.data;
            return {data: user};
        }
        return {data: {} as User, error: {code: "", message: "", display: "Ukjent feil."}}
    } catch (error: any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {data: {} as User, error: errorResponse}
    }
}

export interface UsersPagedResult {
    data: UsersPaged
    error?: ErrorResponse
}

export interface UsersPaged {
    items: User[],
    totalPages: number,
    pageNumber: number,
    totalCount: number
}

export const getUsersBySearch = async (search: string, page: number, count: number): Promise<UsersPagedResult> => {
    try {
        const result = await axios.get(URLS.AUTH.USERS, {params: {search: search, page: page, count: count}})

        if (result.data != null) {
            let data = result.data as UsersPaged;
            return {data: data}
        }
        return {data: {} as UsersPaged, error: {code: '', display: 'Tom liste', message: ''}}
    } catch (error: any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {data: {} as UsersPaged, error: errorResponse}
    }
}