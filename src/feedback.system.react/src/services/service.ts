export interface ErrorResponse {
    code: string,
    display: string,
    message: string,
}

export interface DefaultResponse {
    succeeded: boolean,
    error?: ErrorResponse
}