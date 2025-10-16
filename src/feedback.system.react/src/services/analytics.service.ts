import axios from "axios";
import {URLS} from "../constants/urls";
import {ErrorResponse} from "./service";
import {Dayjs} from "dayjs";

export const getTotalFeedbacksByTypes = async (from : Dayjs, to: Dayjs): Promise<TotalFeedbackTypesResponse> => {
    try {
        const result = await axios.get(URLS.ANALYTICS.TOTAL_FEEDBACKS_BY_TYPES, {params: {from:from.toISOString(), to:to.toISOString()}})
        if (result.data != null) {
            console.log(result.data)
            let feedbackTypes= result.data as FeedbackTypes;
            return {succeeded: true, types: feedbackTypes}
        }
        return {succeeded: false, types: {} as FeedbackTypes, error: {
                display: "Totalt antall for alle tilbakemeldings typer ikke funnet",
                code: "",
                message: "",

            }}
    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {types:{} as FeedbackTypes, succeeded: false, error: errorResponse}
    }
}

 interface FeedbackTypes {
    totalGeneral: number,
    totalFunctionalities: number,
    totalIssues: number
}

export interface TotalFeedbackTypesResponse {
    types: FeedbackTypes
    succeeded: boolean,
    error?: ErrorResponse
}

export interface AverageProcessingTimeResponse {
    time: number
    succeeded: boolean,
    error?: ErrorResponse
}


export const getAverageProcessingTime = async (from : Dayjs, to: Dayjs): Promise<AverageProcessingTimeResponse> => {
    try {
        const result = await axios.get(URLS.ANALYTICS.AVERAGE_PROCESSING_TIME, {params: {from:from.toISOString(), to:to.toISOString()}})
        if (result.data != null) {
            console.log(result.data)
            let time= result.data as number;
            return {succeeded: true, time: time}
        }
        return {succeeded: false, time: 0, error: {
                display: "Kunne ikke få takk i behandlingstid.",
                code: "",
                message: "",

            }}
    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {time:0, succeeded: false, error: errorResponse}
    }
}

export interface TrafficByTimeResponse {
    traffic: number
    succeeded: boolean,
    error?: ErrorResponse
}
export const getTrafficByTime = async (from : Dayjs, to: Dayjs): Promise<TrafficByTimeResponse> => {
    try {
        const result = await axios.get(URLS.ANALYTICS.TRAFFIC_BY_TIME, {params: {from:from.toISOString(), to:to.toISOString()}})
        if (result.data != null) {
            console.log(result.data)
            let traffic= result.data as number;
            return {succeeded: true, traffic: traffic}
        }
        return {succeeded: false, traffic: {} as number, error: {
                display: "Kunne ikke få takk i behandlingstid.",
                code: "",
                message: "",

            }}
    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {traffic:{} as number, succeeded: false, error: errorResponse}
    }
}
