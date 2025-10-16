import React, {useEffect, useState} from "react";
import {Category} from "../../../services/feedbackmanager.service";
import {Box, Chip, Tooltip, Typography} from "@mui/material";
import {capitalizeFirst} from "../../../utils/stringUtils";

type Props = {
    category : Category
    showLabel?: boolean
}

const CategoryChip = (props : Props) => {


    return (<>
        {
            props.category ?
                props.category.value != "Empty" ?
                    <Box display="flex" flexDirection="row"  columnGap={1} alignItems="center">
                        {props.showLabel ? <Typography>Kategori: </Typography> : null}

                    <Tooltip title={"Kategori"}>
                        <Chip  sx={{backgroundColor:'tertiary.light', filter:'brightness(95%)'}} label={<Typography
                        sx={{
                            wordBreak: 'break-all',
                            whiteSpace: 'normal',
                            overflow: 'hidden',
                            display: '-webkit-box',
                            WebkitBoxOrient: 'vertical',
                            WebkitLineClamp: 1,
                            maxWidth:'250px',
                            fontSize:15
                        }}
                        >{capitalizeFirst(props.category.value)}</Typography>}  />
                    </Tooltip>
                    </Box>
                    :null
                : null
        }
    </>)
}
export default CategoryChip;