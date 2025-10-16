import React from "react";
import {
    AddComment, BarChart,
    Dashboard,
    Error,
    History,
    Logout, Notifications, Settings,
    Terminal,
    ThumbsUpDown
} from "@mui/icons-material";

// Local imports
import {PATH} from "../../constants/paths";
import {COLOR} from "../../constants/colors";
import {Roles} from "../../constants/roles";

// If a new list of type DrawerItem is to be added, it has to be added to the DrawerItems list.
// If list is added to DrawerItems it will automatically show up on the drawer.

export type DrawerItem = {
    key: string,
    text: string,
    icon: React.ReactNode,
    endpoint: string,
    itemBackgroundColor?: string
}

export type DrawerItemList = {
    header: string,
    showHeader: boolean,
    authorizedRoles: string[],
    headerBackgroundColor?: string,
    headerColorBrightness?: string,
    headerClickable?: boolean,
    headerEndpoint?: string,
    itemsBackgroundColor?: string,
    itemsRoundedEdges?: boolean,
    itemsEdgesRadius?: number,
    items: DrawerItem[],
}

const DEFAULT_EDGE_RADIUS: number = 8;

const GeneralDrawerItems: DrawerItemList = {
    header: 'Generelt',
    authorizedRoles: [Roles.Admin, Roles.User],
    showHeader: false,
    items: [
        {
            key: 'overview',
            text: 'Oversikt',
            icon: <Dashboard/>,
            endpoint: PATH.OVERVIEW
        },
        // {
        //     key: 'search',
        //     text: 'Søk',
        //     icon: <Search/>,
        //     endpoint: PATH.SEARCH
        // },
    ]
}

const FeedbacksDrawerItems: DrawerItemList = {
    header: 'Alle tilbakemeldinger',
    authorizedRoles: [Roles.Admin, Roles.User],
    showHeader: true,
    headerColorBrightness: '90%',
    itemsBackgroundColor: COLOR.TERTIARY_MAIN,
    itemsRoundedEdges: true,
    itemsEdgesRadius: DEFAULT_EDGE_RADIUS,
    items: [
        {
            key: 'general_feedbacks',
            text: 'Generelle',
            icon: <ThumbsUpDown/>,
            endpoint: PATH.FEEDBACKS.GENERAL,
        },
        {
            key: 'functionalities',
            text: 'Ønsket funksjonalitet',
            icon: <Terminal/>,
            endpoint: PATH.FEEDBACKS.FUNCTIONALITY
        },
        {
            key: 'issues',
            text: 'Feilsituasjoner',
            icon: <Error/>,
            endpoint: PATH.FEEDBACKS.ISSUE
        }
    ]
}

const FeedbackManagerDrawerItems: DrawerItemList = {
    header: 'Tilbakemeldingsverktøy',
    authorizedRoles: [Roles.Admin, Roles.User],
    showHeader: false,
    items: [
        {
            key: 'create_feedback',
            text: 'Lag ny tilbakemelding',
            icon: <AddComment/>,
            endpoint: PATH.FEEDBACK.CREATE
        },
        {
            key: 'my_feedbacks',
            text: 'Mine tilbakemeldinger',
            icon: <History/>,
            endpoint: PATH.FEEDBACK.HISTORY
        }
    ]
}

const AccountDrawerItems: DrawerItemList = {
    header: 'Konto',
    authorizedRoles: [Roles.Admin, Roles.User],
    showHeader: true,
    headerColorBrightness: '90%',
    itemsRoundedEdges: true,
    itemsEdgesRadius: DEFAULT_EDGE_RADIUS,
    items: [
        {
            key: "notifications",
            text: 'Notifikasjoner',
            icon: <Notifications/>,
            endpoint: PATH.NOTIFICATIONS,
        },
        {
            key: "logout",
            text: 'Logg ut',
            icon: <Logout/>,
            endpoint: PATH.LOGOUT,
            itemBackgroundColor: COLOR.TERTIARY_DARK,
        },
    ]
};

const ModerationDrawerItems: DrawerItemList = {
    header: 'Moderasjon',
    authorizedRoles: [Roles.Admin, Roles.Developer],
    showHeader: true,
    headerColorBrightness: '90%',
    itemsRoundedEdges: true,
    itemsEdgesRadius: DEFAULT_EDGE_RADIUS,
    items: [
        {
            key: "analytics",
            text: 'Statistikk',
            icon: <BarChart/>,
            endpoint: PATH.ANALYTICS
        },
        {
            key: "settings",
            text: 'Innstillinger',
            icon: <Settings/>,
            endpoint: PATH.SETTINGS
        }
    ]
}


// Add all new lists of DrawerItem here.
export const DrawerItems: DrawerItemList[] =
    [GeneralDrawerItems, FeedbacksDrawerItems, FeedbackManagerDrawerItems, ModerationDrawerItems, AccountDrawerItems];

