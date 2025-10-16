import React, {Suspense} from "react";
import {BrowserRouter as Router, Navigate, Route, Routes} from "react-router-dom";
import {CircularProgress} from "@mui/material";

// Local imports
import PrivateDrawerRoutes from "./PrivateDrawerRoutes";
import AuthRoute from "./AuthRoute";
import {PATH} from "../constants/paths";

// Pages
import LoginPage from "../pages/AuthPages/LoginPage";
import RegisterPage from "../pages/AuthPages/RegisterPage";
import OverviewPage from "../pages/OverviewPage/OverviewPage";
import DrawerNavigation from "../navigation/drawer/DrawerNavigation";
import LogoutPage from "../pages/AuthPages/LogoutPage";
import CreateFeedbackPage from "../pages/FeedbackManagerPages/CreateFeedbackPage";
import MyFeedbacksPage from "../pages/FeedbackManagerPages/MyFeedbacksPage";
import GeneralFeedbacksPage from "../pages/FeedbacksPages/GeneralFeedbacksPage";
import FunctionalitiesPage from "../pages/FeedbacksPages/FunctionalitiesPage";
import IssuesPage from "../pages/FeedbacksPages/IssuesPage";
import FullFeedbackPage from "../pages/FeedbackManagerPages/FullFeedbackPage";
import AnalyticsPage from "../pages/AnalyticsPage";
import SettingsPage from "../pages/SettingsPage";
import NotificationsPage from "../pages/NotificationsPage";


const AllRoutes = () => {
    const drawerNavigation = <DrawerNavigation/>

    return (
        <Suspense fallback={<CircularProgress/>}>
            <Router>
                <Routes>
                    {/* GENERAL ROUTES (DOES NOT NEED AUTHENTICATION) */}

                    {/* AUTHENTICATION ROUTES */}
                    <Route path={PATH.LOGIN} element={<AuthRoute outlet={<LoginPage/>}/>}/>
                    <Route path={PATH.REGISTER} element={<AuthRoute outlet={<RegisterPage/>}/>}/>
                    <Route path={PATH.ALL} element={<AuthRoute outlet={<Navigate to={PATH.LOGIN}/>}/>}/>

                    {/* PRIVATE ROUTES (NEEDS AUTHENTICATION) */}
                    <Route element={<PrivateDrawerRoutes drawer={drawerNavigation}/>}>
                        {/** DEFAULT ROUTES **/}
                        <Route path={PATH.DEFAULT} element={<Navigate to={PATH.OVERVIEW}/>}/>
                        <Route path={PATH.OVERVIEW} element={<OverviewPage/>}/>

                        {/** FEEDBACKS ROUTES **/}
                        <Route path={PATH.FEEDBACKS.GENERAL} element={<GeneralFeedbacksPage/>}/>
                        <Route path={PATH.FEEDBACKS.FUNCTIONALITY} element={<FunctionalitiesPage/>}/>
                        <Route path={PATH.FEEDBACKS.ISSUE} element={<IssuesPage/>}/>

                        {/** FEEDBACK MANAGER ROUTES **/}
                        <Route path={PATH.FEEDBACK.CREATE} element={<CreateFeedbackPage/>}/>
                        <Route path={PATH.FEEDBACK.HISTORY} element={<MyFeedbacksPage/>}/>
                        <Route path={PATH.FEEDBACK.GET + "/:id"} element={<FullFeedbackPage/>}/>

                        {/** MODERATION ROUTES **/}
                        <Route path={PATH.ANALYTICS} element={<AnalyticsPage/>}/>
                        <Route path={PATH.SETTINGS} element={<SettingsPage/>}/>

                        {/** ACCOUNT ROUTES **/}
                        <Route path={PATH.NOTIFICATIONS} element={<NotificationsPage/>}/>
                        <Route path={PATH.LOGOUT} element={<LogoutPage/>}/>
                    </Route>
                </Routes>
            </Router>
        </Suspense>
    );
};

export default AllRoutes;