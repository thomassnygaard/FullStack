import React, {useEffect, useState} from "react";
import {Avatar, Badge, Box, CircularProgress, Tooltip, Typography} from "@mui/material";
import {
    SupervisedUserCircleRounded
} from "@mui/icons-material";
import {getUserById, User} from "../../services/auth.service";
import {capitalizeFirst} from "../../utils/stringUtils";

type Props = {userId : string, showText?: boolean, textAlignLeft?: boolean, isSmall?: boolean}

const UserAvatar = (props : Props) => {
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState<string | undefined>();
    const [user, setUser] = useState<User>()
    const [initials, setInitials] = useState("");


    const handleSettingInitials = (firstName : string, lastName : string) => {
        const firstNameInitial = firstName.at(0);
        const lastNameInitial = lastName.at(0);
        if (firstNameInitial != undefined && lastNameInitial != undefined) {
        setInitials(firstNameInitial+lastNameInitial)
    }}

    async function handleGetUser() {
        setIsLoading(true)
        try {
            await getUserById(props.userId).then(value => {
                setUser(value.data);
                handleSettingInitials(value.data.firstName.toUpperCase(), value.data.lastName.toUpperCase())
            });
        } catch (error) {
            console.log(error)
            setError("Failed to fetch user");
        }
        setIsLoading(false)
    }
    useEffect(()=>{
        handleGetUser();
    }, [props.userId])

    return (
        <>
            { isLoading ? <CircularProgress size={15}/> :

        <Box display="flex" justifyContent="center" flexDirection="row" alignItems="center" columnGap={1}>
            <Tooltip title={user ? capitalizeFirst(user.firstName) + " " + capitalizeFirst(user.lastName) + " " + `(${capitalizeFirst(user.role)})`  : null}>
                <Badge
                    overlap="circular"
                    anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
                    badgeContent={
                            user ? user.role.toLowerCase() == "admin" ?
                                <Box sx={{  borderRadius: '50%',
                                    overflow: 'hidden', backgroundColor:'secondary.dark'}} justifyContent="center" alignItems="center">
                                    <SupervisedUserCircleRounded sx={{color:  'primary.dark', padding:0, margin:0,width: props.isSmall ? 14 : null, height: props.isSmall ? 14 : null, }}/>
                                </Box>
                                : null : null

                    }
                >
            <Avatar sx={{width: props.isSmall ? 28 : null, height: props.isSmall ? 28 : null,     fontSize:  props.isSmall ? 14 : null}} >
                {
                    initials ? initials : null
                }
            </Avatar>
                </Badge>
            </Tooltip>
            {
                props.showText ?
                        <Typography
                            sx={{
                                overflow: 'hidden',
                                display: '-webkit-box',
                                WebkitBoxOrient: 'vertical',
                                WebkitLineClamp: 1,
                                wordBreak: 'break-all',
                                flexGrow: 1,

                            }}
                        >
                            {user ? capitalizeFirst(user.firstName) + " " + capitalizeFirst(user.lastName) : null}
                        </Typography>
                    : null
            }
        </Box>
            }
        </>
)
}


export default UserAvatar;