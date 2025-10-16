import {DefaultResponse, ErrorResponse} from "./service";
import axios from "axios";
import {URLS} from "../constants/urls";

export interface StatusUpdate {
    id: string | undefined,
    status: string | undefined,
}

export const setFeedbackStatusById = async (statusUpdate: StatusUpdate): Promise<DefaultResponse> => {
    try {
        await axios.post(URLS.FEEDBACK_MODERATION.UPDATE_STATUS, statusUpdate)
        return {succeeded: true}
    } catch (error: any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {succeeded: false, error: errorResponse}
    }
}


export interface FeedbackUpdateCreate {
    Id: string | undefined,

    ReferenceId : string | undefined,
    Title : string |undefined,
    Text: string | undefined
}
export interface FeedbackUpdateCreateResponse {
    succeeded: boolean,
    error?: ErrorResponse
}

export const createUpdate = async (update: FeedbackUpdateCreate): Promise<FeedbackUpdateCreateResponse> => {
    try {
        await axios.post(URLS.FEEDBACK_MODERATION.CREATE_UPDATE, update)
        return {succeeded: true}
    } catch (error: any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {succeeded: false, error: errorResponse}
    }
}