import * as React from 'react';
import TextField from '@mui/material/TextField';
import Autocomplete from '@mui/material/Autocomplete';
import {getUsersBySearch, User} from "../../services/auth.service";
import {useEffect, useState} from "react";
import {AutocompleteInputChangeReason} from "@mui/material";
import {capitalizeFirst} from "../../utils/stringUtils";


type Props = {
    userSelected: (user: User  | null) => void
}


const UsersSelect =(props : Props) => {
    const [users, setUsers] = useState<User[]>([]);
    const [searchText, setSearchText] = useState('');
    const [isLoading, setIsLoading] = useState(false);


    useEffect(() => {
        async function fetchUsers() {
            setIsLoading(true)
            const result = await getUsersBySearch(searchText, 1, 10);
            const items = result.data.items;
            if(items.length != 0)
                setUsers(items);
            setIsLoading(false);
        }

        fetchUsers();

        if(searchText === "" ) {
            props.userSelected(null)
        }
    }, [searchText])

    const handleSearchChange = (event: React.SyntheticEvent<Element, Event>,
                                value: string,
                                reason: AutocompleteInputChangeReason) => {
        setSearchText(value);
    }



    return (
        <>
            <Autocomplete
                renderInput={(params) => <TextField sx={{borderRadius:2}} {...params} label="Brukersøk" variant="outlined"/>}
                options={users}
                disablePortal
                clearOnBlur={false}
                clearOnEscape
                getOptionLabel={(option) => `${capitalizeFirst(option.firstName)} ${capitalizeFirst(option.lastName)}`}
                onInputChange={handleSearchChange}
                onChange={(event, newValue) => newValue != null ? props.userSelected(newValue) : null}
                value={null}
                loading={isLoading}
                fullWidth
            />
        </>
    );
}

export default UsersSelect;
