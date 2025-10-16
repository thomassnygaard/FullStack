
const BASE_URL = 'http://localhost:5119/api/';

export const URLS = {
    BASE: BASE_URL,
    AUTH: {
        LOGIN: BASE_URL + 'user-module/authenticate',
        REGISTER: BASE_URL + 'user-module/register',
        GET: BASE_URL + 'user-module/get',
        USERS: BASE_URL + 'user-module/users'
    },
    FEEDBACK_MANAGER: {
        CREATE: BASE_URL+'feedback-module/create',
        HISTORY: BASE_URL+'feedback-module/history',
        GET: BASE_URL+'feedback-module/get',
        FEEDBACKS: BASE_URL+'feedback-module/feedbacks',
        DELETE: BASE_URL+'feedback-module/delete',
        UPDATES: BASE_URL +'feedback-module/updates',
        GET_TITLE: BASE_URL +'feedback-module/get-title',
        CATEGORIES: BASE_URL+'feedback-module/categories',
        ALL_CATEGORIES : BASE_URL+'feedback-module/all-categories'
    },
    FEEDBACK_MODERATION: {
        UPDATE_STATUS: BASE_URL + 'feedback-module/moderate/update-status',
        CREATE_UPDATE: BASE_URL + 'feedback-module/moderate/create-update',
        CREATE_CATEGORY: BASE_URL + 'feedback-module/moderate/create-category',
        DELETE_CATEGORY: BASE_URL + 'feedback-module/moderate/delete-category',
        PUBLISH: BASE_URL + 'feedback-module/moderate/publish'
    },
    COMMENT_MANAGER: {
        CREATE: BASE_URL + 'comment-module/create',
        COMMENTS: BASE_URL + 'comment-module/comments',
        TOTAL_COMMENTS: BASE_URL + 'comment-module/total-comments',
        DELETE: BASE_URL + 'comment-module/delete'
    },
    IMAGE_MANAGER: {
        UPLOAD_MANY: BASE_URL + 'image-module/upload-many',
        DOWNLOAD: BASE_URL + 'image-module/download'
    },
    RATING_MANAGER: {
        LIKE: BASE_URL + 'rating-module/rating/like',
        TOTAL_LIKES: BASE_URL + 'rating-module/rating/total-likes'
    },
    STAR_MANAGER: {
        STAR: BASE_URL + 'rating-module/star/star',
        AVERAGE_STARS: BASE_URL + 'rating-module/star/average-stars'
    },
    NOTIFICATION_MANAGER: {
        NOTIFICATIONS: BASE_URL+'notification-module/notifications'
    },
    ANALYTICS: {
        TOTAL_FEEDBACKS_BY_TYPES: BASE_URL + 'analytics-module/total-feedbacks-by-types',
        AVERAGE_PROCESSING_TIME: BASE_URL + 'analytics-module/average-processing-time',
        TRAFFIC_BY_TIME: BASE_URL + 'analytics-module/traffic'
    }
}