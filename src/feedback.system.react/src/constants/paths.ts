// All paths in the application are defined here to prevent typing wrong path when using same path multiple times.
export const PATH = {
    ALL: '/*',
    DEFAULT: '/',
    LOGIN: '/login',
    REGISTER: '/register',
    OVERVIEW: '/overview',
    SEARCH: '/search',
    LOGOUT: '/logout',

    NOTIFICATIONS: '/notifications',

    FEEDBACK: {
        CREATE: '/feedback/create',
        HISTORY: '/feedback/history',
        GET: '/feedback/get'
    },

    // Feedbacks paths:
    FEEDBACKS: {
        GENERAL: '/feedbacks/general',
        FUNCTIONALITY: '/feedbacks/functionality',
        ISSUE: '/feedbacks/issue',
    },

    ANALYTICS: '/analytics',
    SETTINGS: '/settings'
}