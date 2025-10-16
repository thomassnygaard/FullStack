import axios from "axios";
import {DefaultResponse, ErrorResponse} from "./service";
import {URLS} from "../constants/urls";

export interface CommentModel {
    id: string,
    text: string,
    userId: string,
    referenceId: string,
    atCreated: string,
    atEdited: string,
}

export const getCommentsById = async (commentId: string, page: number, count: number): Promise<CommentsPagedResult> => {
    try {
        const result = await axios.get(URLS.COMMENT_MANAGER.COMMENTS, {
            params: {
                ReferenceId: commentId,
                Page: page,
                Count: count
            }
        })

        if (result.data != null) {
            let data = result.data as CommentsPaged;
            return {data: data}
        }
        return {data: {} as CommentsPaged, error: {code: '', display: 'Tom liste', message: ''}}
    } catch (error: any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {data: {} as CommentsPaged, error: errorResponse}
    }
}

export interface CommentsPaged {
    items: CommentModel[],
    totalPages: number,
    pageNumber: number,
    totalCount: number
}

export interface CommentsPagedResult {
    data: CommentsPaged
    error?: ErrorResponse
}

export interface CommentCreate {
    ReferenceId: string | undefined,

    ReferenceUserId: string | undefined,
    Text: string | undefined

}

export interface CommentCreateResponse {
    succeeded: boolean,
    error?: ErrorResponse
}

export const createComment = async (comment: CommentCreate): Promise<CommentCreateResponse> => {
    try {
        await axios.post(URLS.COMMENT_MANAGER.CREATE, comment)
        return {succeeded: true}
    } catch (error: any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {succeeded: false, error: errorResponse}
    }
}

export const getTotalCommentsByFeedbackId = async (id : string): Promise<GetTotalCommentsResponse> => {
    try {
        const result = await axios.get(URLS.COMMENT_MANAGER.TOTAL_COMMENTS, {
            params : {
                ReferenceId : id
            }
        })
        if (result.data != null) {
            let totalComments = result.data;
            return {succeeded: true, totalComments: totalComments}
        }
        return {succeeded: false, totalComments: 0, error: {
                display: "Totalt antall kommentarer ikke funnet",
                code: "",
                message: "",

            }}
    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {totalComments:0, succeeded: false, error: errorResponse}
    }
}

export interface GetTotalCommentsResponse {
    totalComments : number ,
    succeeded: boolean,
    error ? : ErrorResponse
}


export const deleteComment = async (id : string): Promise<DefaultResponse> => {
    try {
        const result = await axios.delete(URLS.COMMENT_MANAGER.DELETE, {
            data : {
                id : id
            }
        })
        if (result.data != null) {
            return {succeeded: true}
        }
        return {succeeded: false, error: {
                display: "Kunne ikke slette kommentar.",
                code: "",
                message: "",

            }}
    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return { succeeded: false, error: errorResponse}
    }
}
