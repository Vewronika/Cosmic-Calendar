export const APP_CONFIG = {
    API: {
        BASE_URL: import.meta.env.VITE_API_BASE_URL,
        ENDPOINTS: {
            AUTH: {
                LOGIN: '/auth/login',
                REGISTER: '/auth/register',
                REFRESH: '/auth/refresh',
            },
            EVENTS: '/events',
            STARS: '/stars',
        }
    },
    ROUTES: {
        HOME: '/',
        EVENTS: '/events',
        LOGIN: '/login',
        REGISTER: '/register',
        STARS: '/stars',
        PROFILE: '/profile',
    }
};
