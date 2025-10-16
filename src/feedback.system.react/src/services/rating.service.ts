import {DefaultResponse, ErrorResponse} from "./service";
import axios from "axios";
import {URLS} from "../constants/urls";

export interface LikeCreate{
    referenceId : string | undefined
}
export const createLikeByReferenceId = async (like : LikeCreate): Promise<DefaultResponse> => {
    try {
        await axios.post(URLS.RATING_MANAGER.LIKE, like)
        return {succeeded: true}
    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {succeeded: false, error: errorResponse}
    }
}

export const getLikesByReferenceId = async (id : string): Promise<GetTotalLikesResponse> => {
    try {
        const result = await axios.get(URLS.RATING_MANAGER.TOTAL_LIKES, {
            params : {
                ReferenceId : id
            }
        })
        if (result.data != null) {
            let totalLikes = result.data as TotalLikes;
            return {succeeded: true, totalLikes: totalLikes}
        }
        return {succeeded: false, totalLikes : {} as TotalLikes, error: {
            display: "Totalt antall likerklikk ikke funnet",
                code: "",
                message: "",
            }}
    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {totalLikes : {} as TotalLikes, succeeded: false, error: errorResponse}
    }
}

export interface TotalLikes {
    totalLikes: number,
    isLiked: boolean
}
export interface GetTotalLikesResponse {
    totalLikes : TotalLikes ,
    succeeded: boolean,
    error ? : ErrorResponse
}

export interface StarCreate{
    referenceId : string | undefined
    value : number
}
export const createStarByFeedbackId = async (star : StarCreate): Promise<DefaultResponse> => {
    try {
        await axios.post(URLS.STAR_MANAGER.STAR, star)
        return {succeeded: true}
    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {succeeded: false, error: errorResponse}
    }
}

export const getStarsByFeedbackId = async (id : string): Promise<GetAverageStarsResponse> => {
    try {
        const result = await axios.get(URLS.STAR_MANAGER.AVERAGE_STARS, {
            params : {
                ReferenceId : id
            }
        })
        if (result.data != null) {
            let averageStars = result.data as AverageStars;
            return {succeeded: true, averageStars: averageStars}
        }
        return {succeeded: false, averageStars : {} as AverageStars, error: {
                display: "Stjerner ikke funnet",
                code: "",
                message: "",
            }}
    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {averageStars : {} as AverageStars, succeeded: false, error: errorResponse}
    }
}

export interface AverageStars {
    averageStars: number,
    star: number
}
export interface GetAverageStarsResponse {
    averageStars : AverageStars ,
    succeeded: boolean,
    error ? : ErrorResponse
}