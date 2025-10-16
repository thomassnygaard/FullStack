import React, {ReactNode} from "react";
import Box from "@mui/material/Box";

type Props = {
    Header: ReactNode,
    Main: ReactNode,
    Footer?: ReactNode,
    mainColor?: string

    height?:string
    rounded?: boolean
    sidePadding?: string
    sideContentPadding?: string
}
const FeedbackComponentLayout = (props: Props) => {
    const drawerWidth = 280;
    return (
        <Box display='grid' sx={{pl: props.sidePadding, pr: props.sidePadding, height: props.height ? props.height : "auto"}}>
            <Box sx={{padding: '16px'}}>
                <Box sx={{
                    backgroundColor: props.mainColor,
                    filter: 'brightness(98%)',
                    padding: '16px',
                    borderRadius: props.rounded ? '8px' : 0
                }}>
                    {props.Header}
                </Box>
                <Box sx={{
                    pt: '16px',
                    pb: '16px',
                    pl: props.sideContentPadding,
                    pr: props.sideContentPadding,
                    filter: 'brightness(100%)'
                }}>
                    {props.Main}
                </Box>
                {props.Footer ?
                    <Box sx={{
                        alignSelf: 'center',
                        backgroundColor: props.mainColor,
                        filter: 'brightness(95%)',
                        padding: '16px',
                        borderRadius: props.rounded ? '8px' : 0
                    }}>
                        {props.Footer}
                    </Box>
                    : null
                }
            </Box>
        </Box>
    )
}

export default FeedbackComponentLayout;