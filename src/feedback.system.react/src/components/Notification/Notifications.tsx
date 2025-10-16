import React, {useEffect, useState} from "react";
import {Box, Divider, Typography} from "@mui/material";
import {getNotificationsByUserId, Notification} from "../../services/notificationmanager.service";
import useUser from "../../shared/hooks/useUser";
import {DataGrid, GridColDef} from "@mui/x-data-grid";
import UserAvatar from "../User/UserAvatar";
import DateFormatted from "../../shared/components/DateFormatted";
import FeedbackTitle from "../Feedback/FeedbackTitle";


// Local imports
//...

export function translateNotificationTypes(type: string): string {
    switch (type) {
        case "Status":
            return "Status endret";
        case "Comment":
            return "Kommentar";
        case "Rating":
            return "Likerklikk"
        default:
            return type;
    }
}


const columns: GridColDef[] = [
    {
        field: 'notifierId',
        headerName: 'Bruker',
        editable: false,
        flex: 1,

        renderCell: (params) => <UserAvatar userId={params.value} showText={true} isSmall={true}/>
    },
    {
        field: 'referenceId',
        headerName: 'Tilbakemelding',
        editable: false,
        flex: 1,
        renderCell: (params) => <FeedbackTitle id={params.value}/>
    },
    {
        field: 'notifiedAt',
        headerName: 'Dato',
        editable: false,
        flex: 1,
        renderCell: (params) => <DateFormatted date={params.value}/>
    },
    {
        field: 'type',
        headerName: 'Type',
        type: 'number',
        flex: 1,
        editable: false,
        renderCell: params => translateNotificationTypes(params.value)
    },
    {
        field: 'value',
        headerName: 'Verdi',
        type: 'number',
        flex: 1,
        editable: false,
    }
];
const Notifications= () => {
    const [isLoading, setIsLoading] = useState(false);
    const [notifications, setNotifications] = useState<Notification[]>();
    const [maxPage, setMaxPage] = useState(0);
    const [totalCount, setTotalCount] = useState(0);
    const [error, setError] = useState<string | undefined>();
    const {user} = useUser();

    const [paginationModel, setPaginationModel] = React.useState({
        page: 0,
        pageSize: 10,
    });


    async function handleGetNotifications() {
        setIsLoading(true)
        try {
            console.log(paginationModel.page)
            await getNotificationsByUserId(user.id, paginationModel.page+1, paginationModel.pageSize).then(value => {
                setNotifications(value.data.items);
                setMaxPage(value.data.totalPages)
                setTotalCount(value.data.totalCount)
            });
        } catch (error) {
            console.log(error)
            setError("Failed to fetch feedbacks");
        }
        setIsLoading(false)
    }


    useEffect(() => {
        handleGetNotifications();
    }, [paginationModel])


    return(
        <>
            <Typography sx={{color:'primary.dark'}} fontSize={40}>Notifikasjoner</Typography>
            <Box  sx={{ backgroundColor: 'secondary.light', padding: 2, borderRadius: 4, mt:'16px'}}>

                {
                    notifications ? notifications.length != 0 ?
                        <Box>
                            <Divider/>
                            <DataGrid
                                rowCount={totalCount}
                                loading={isLoading}
                                columns={columns}
                                rows={notifications}
                                onPaginationModelChange={setPaginationModel}
                                paginationMode="server"
                                paginationModel={paginationModel}
                            />
                        </Box>


                        : <Box display="flex" justifyContent="center" alignItems="center" flexDirection="row" sx={{p:'32px'}}>
                            <Typography fontSize={25}>Du har ingen notifikasjoner for tiden.</Typography>
                        </Box> : null
                }

            </Box>
        </>
    );
}
export  default Notifications;