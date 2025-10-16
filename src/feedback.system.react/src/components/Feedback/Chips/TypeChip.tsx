import {Box, Chip, Tooltip, Typography} from "@mui/material";
import {capitalizeFirst} from "../../../utils/stringUtils";
import React from "react";
import {FeedbackTypeDisplay} from "../../../utils/functionUtils";

type Props = {
    type : FeedbackTypeDisplay
    showLabel?: boolean

    outlined?: boolean
}

const TypeChip = (props : Props) => {


    return (<>
        {
            props.type ?

                <Box display="flex" flexDirection="row"  columnGap={1} alignItems="center">
                    {props.showLabel ? <Typography>Type: </Typography> : null}

                    <Tooltip title={"Type"}>
                        <Chip
                            variant={props.outlined ? "outlined" : "filled"}  label={<Typography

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
                        >{capitalizeFirst(props.type.text)}</Typography>}  />
                    </Tooltip>
                </Box>

                : null
        }
    </>)
}
export default TypeChip;