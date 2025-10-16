import React from "react";
import {Box, Step, StepConnector, StepLabel, Stepper} from "@mui/material";
import {Statuses} from "../../constants/statuses";

type Props = {
    status: string,
}

type step = {
    status: string
    text: string
    step: number
}

const steps: step[] = [
    {
        status: Statuses.Pending,
        text: 'Ventende',
        step: 0
    },
    {
        status: Statuses.InProgress,
        text: 'Under behandling',
        step: 1
    },
    {
        status: Statuses.Completed,
        text: 'Ferdig',
        step: 2
    }
]

const FeedbackStatus = (props: Props) => {

    function getCurrentStep(): number {
        const currentStep = steps.find((step) => step.status === props.status);
        return currentStep ? currentStep.step : 0;
    }

    return (
        <>
            {props.status != "" ?
                <Box sx={{backgroundColor: 'secondary.light', pt: '16px', pb: '16px'}}>
                    <Box justifyContent='space-between' flexDirection='row'>
                        <Stepper sx={{color: 'primary.dark'}} activeStep={getCurrentStep()} alternativeLabel
                                 connector={<StepConnector/>}>
                            {steps.map((step) => (
                                <Step key={step.status}>
                                    <StepLabel>{step.text}</StepLabel>
                                </Step>
                            ))}
                        </Stepper>
                    </Box>
                </Box>
                : null}
        </>
    )
}
export default FeedbackStatus;

