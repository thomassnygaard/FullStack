import axios from "axios";
import {URLS} from "../constants/urls";
import {DefaultResponse, ErrorResponse} from "./service";

export interface FeedbackCreate {
    title: string| undefined,
    text: string|undefined,
    type:  string|undefined,
    id : string,
    categoryId?: string
}

export interface Feedback {
    id:string,
    text: string,
    title: string,
    userId: string,
    status: Status,
    category: Category,
    type:string,
    difficultyType: string,
    dateEstimated: string,

    published: boolean,
    createdAt: string,
    editedAt: string,
    pingedAt: string,
    totalLikes: number,
    firstName: string,
    lastName: string,
}
export interface Category {
    id : string,
    value: string
}
export interface Status {
    userId: string,
    value: string
}

export interface UpdateItem {
    id: string
    userId : string,
    title: string,
    text:string

    atCreated: string
}
export const createFeedback = async (feedback : FeedbackCreate): Promise<DefaultResponse> => {
    try {
        if(feedback.categoryId == "") {
            delete feedback.categoryId;
        }
        const result = await axios.post(URLS.FEEDBACK_MANAGER.CREATE, feedback)
        if(result.data != null) {
            let data = result.data as Feedback;
            return {succeeded: true}
        }
        return { error: {code: '', display: 'Tom liste', message: ''}, succeeded: false}

    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {succeeded: false, error: errorResponse}
    }
}




export interface FeedbacksPagedResult {
    data:FeedbacksPaged
    error?: ErrorResponse
}

export interface FeedbacksPaged {
    items: Feedback[] ,
    totalPages: number,
    pageNumber: number,
    totalCount: number
}

export const getFeedbacksWithSorting = async ( type : string, sortBy : string, page : number, count: number, showPrivate : boolean, userId: string, status : string, categoryId :string): Promise<FeedbacksPagedResult> => {
    try {
        const result = await axios.get(URLS.FEEDBACK_MANAGER.FEEDBACKS, {params: {type: type, sortBy: sortBy, page: page, count: count, showPrivate: showPrivate, userId: userId, status : status, categoryId: categoryId}})

        if(result.data != null) {
            let data = result.data as FeedbacksPaged;
            return {data: data}
        }
        return {data: {} as FeedbacksPaged, error: {code: '', display: 'Tom liste', message: ''}}
    } catch (error :any ) {
        const errorResponse = error.response.data as ErrorResponse;
        return {data: {} as FeedbacksPaged, error: errorResponse }
    }
}

export interface FeedbackByIdResponse {
    feedback: Feedback | undefined,
    succeeded: boolean,
    error: string
}

export const getFeedbackById = async (feedbackId : string): Promise<FeedbackByIdResponse> => {
    try {
        const result = await axios.get(URLS.FEEDBACK_MANAGER.GET, {params: {id: feedbackId}})

        if(result.data != null) {
            let feedback : Feedback;
            feedback = result.data;

            return {succeeded: true, error: "", feedback: feedback};
        }
        return {feedback: undefined, succeeded: false, error: 'Ingen tilbakemelding mottatt'}
    } catch (error) {
        return {feedback: undefined, succeeded: false, error: (error as Error).message}
    }
}
 type DeleteFeedbackResponse= {
    succeeded: boolean,
     error: string
 }

export const deleteFeedback = async (feedbackId : string): Promise<DeleteFeedbackResponse> => {
    try {
        const result = await axios.delete(URLS.FEEDBACK_MANAGER.DELETE, {data: {id: feedbackId}})

        if(result.data != null) {

            return {succeeded: true, error: ""};
        }
        return {succeeded: false, error: 'Kunne ikke slette tilbakemelding'}
    } catch (error) {
        return { succeeded: false, error: (error as Error).message}
    }
}


export interface UpdateItemsPagedResult {
    data: UpdateItemsPaged
    error?: ErrorResponse
}

export interface UpdateItemsPaged {
    items: UpdateItem[] ,
    totalPages: number,
    pageNumber: number,
    totalCount: number
}

export const getUpdatesByFeedbackId = async (feedbackId : string, page : number, count : number): Promise<UpdateItemsPagedResult> => {
    try {
        const result = await axios.get(URLS.FEEDBACK_MANAGER.UPDATES, {params: {id: feedbackId, page: page, count: count}})

        if(result.data != null) {
            let data = result.data as UpdateItemsPaged;
            return {data: data}
        }
        return {data: {} as UpdateItemsPaged, error: {code: '', display: 'Tom liste', message: ''}}
    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {data: {} as UpdateItemsPaged, error: errorResponse }
    }
}


export const getFeedbackTitleById = async (feedbackId : string): Promise<FeedbackTitleByIdResponse> => {
    try {
        const result = await axios.get(URLS.FEEDBACK_MANAGER.GET_TITLE, {params: {id: feedbackId}})

        if(result.data != null) {
            let title = result.data;

            return {succeeded: true, error: "", title: title};
        }
        return {title: "", succeeded: false, error: 'Ingen tilbakemelding tittel mottatt'}
    } catch (error) {
        return {title: "", succeeded: false, error: (error as Error).message}
    }
}

export interface CategoryCreate {
    id : string | undefined,
    value : string | undefined
}
export const createCategory = async (category : CategoryCreate): Promise<DefaultResponse> => {
    try {
        const result = await axios.post(URLS.FEEDBACK_MODERATION.CREATE_CATEGORY, category)
        if(result.data != null) {
            let data = result.data;
            return {succeeded: true}
        }
        return { error: {code: '', display: 'Kunne ikke legge til kategori.', message: ''}, succeeded: false}

    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {succeeded: false, error: errorResponse}
    }
}


type FeedbackTitleByIdResponse= {
    title: string,
    succeeded: boolean,
    error: string
}




export interface CategoriesPagedResult {
    data: CategoriesPaged
    error?: ErrorResponse
}

export interface CategoriesPaged {
    items: Category[] ,
    totalPages: number,
    pageNumber: number,
    totalCount: number
}

export const getCategories = async (): Promise<CategoriesPagedResult> => {
    try {
        const result = await axios.get(URLS.FEEDBACK_MANAGER.CATEGORIES)

        if(result.data != null) {
            let data = result.data as CategoriesPaged;
            return {data: data}
        }
        return {data: {} as CategoriesPaged, error: {code: '', display: 'Tom liste', message: ''}}
    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {data: {} as CategoriesPaged, error: errorResponse }
    }
}

export interface CategoriesResult {
    data: Category[]
    error?: ErrorResponse
}


export const getAllCategories = async (): Promise<CategoriesResult> => {
    try {
        const result = await axios.get(URLS.FEEDBACK_MANAGER.ALL_CATEGORIES)

        if(result.data != null) {
            let data = result.data as Category[];
            return {data: data}
        }
        return {data: {} as Category[], error: {code: '', display: 'Tom liste', message: ''}}
    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {data: {} as Category[], error: errorResponse }
    }
}


export const publishFeedbackToAzureDevOps = async (id: string): Promise<DefaultResponse> => {
    try {
        const result = await axios.post(URLS.FEEDBACK_MODERATION.PUBLISH, {id: id})

        if(result.data == true) {
            return {succeeded: true}
        }
        return {succeeded:false, error: {message:"", code:"", display:"Kunne ikke publisere tilbakemelding til Azure DevOps"}}
    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {succeeded: false, error: errorResponse}
    }
}