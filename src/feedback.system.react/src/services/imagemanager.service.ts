import {DefaultResponse, ErrorResponse} from "./service";
import axios from "axios";
import {URLS} from "../constants/urls";

export const uploadImages = async (form : FormData): Promise<DefaultResponse> => {
    try {
        await axios.post(URLS.IMAGE_MANAGER.UPLOAD_MANY, form)
        return {succeeded: true}
    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {succeeded: false, error: errorResponse}
    }
}

export const downloadImages = async (referenceId : string): Promise<DownloadImagesResponse> => {
    try {
        var result = await axios.get(URLS.IMAGE_MANAGER.DOWNLOAD, {params: {
            id : referenceId
            }
        })
        if(result.data) {
            var images = result.data as Image[]
            return {succeeded: true, images: images}
        }
        return {succeeded: false, error: {code:"", display:"Mottok ingen bilder.", message:""}, images: {} as Image[]}
    } catch (error : any) {
        const errorResponse = error.response.data as ErrorResponse;
        return {succeeded: false, error: errorResponse, images: {} as Image[]}
    }
}

export interface DownloadImagesResponse {
    images: Image[],
    succeeded: boolean,
    error?: ErrorResponse
}

export interface Image {
    uri: string;
    file: File;
}