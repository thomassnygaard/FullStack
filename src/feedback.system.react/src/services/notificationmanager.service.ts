import {ErrorResponse} from "./service";
import axios from "axios";
import {URLS} from "../constants/urls";

export interface Notification {
    id:string,
    notifierId: string,
    notifiedId: string,
    notifiedAt: string,
    type: string,
    referenceId: string,

    value : string
}
export interface NotificationsPaged {
    items: Notification[],
    totalPages: number,
    pageNumber: number,
    totalCount: number
}

export interface NotificationsPagedResult {
    data: NotificationsPaged
    error?: ErrorResponse
}

export const getNotificationsByUserId = async (userId : string, page : number, count : number): Promise<NotificationsPagedResult> => {
    try {
        const result = await axios.get(URLS.NOTIFICATION_MANAGER.NOTIFICATIONS, {params: {userId: userId, page: page, count: count}})

        if(result.data != null) {
            let data = result.data as NotificationsPaged;
            return {data: data}
        }
        return {data: {} as NotificationsPaged, error: {code: '', display: 'Tom liste', message: ''}}
    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {data: {} as NotificationsPaged, error: errorResponse }
    }
}
