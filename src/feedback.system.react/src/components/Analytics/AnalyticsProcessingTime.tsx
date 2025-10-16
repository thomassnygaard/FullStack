import React, {useEffect, useState} from "react";
import dayjs, {Dayjs} from "dayjs";
import {getAverageProcessingTime} from "../../services/analytics.service";
import {Typography} from "@mui/material";
import AnalyticsComponentLayout from "./AnalyticsComponentLayout";

type Props = {
    sidePadding: string
}
const AnalyticsProcessingTime = ({sidePadding} : Props) => {

    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState<string | undefined>();
    const [fromDate, setFromDate] = useState<Dayjs>(dayjs().subtract(30, 'days'));
    const [toDate, setToDate] = useState<Dayjs>(dayjs());
    const [processingTime, setProcessingTime] = useState(0)

    async function handleGetAverageProcessingTime() {
        setIsLoading(true)
        try {
            if (fromDate != null && toDate != null) {
                await getAverageProcessingTime(fromDate, toDate).then(value => {
                    setProcessingTime(value.time);
                });
            }
        } catch (error) {
            console.log(error)
            setError("Failed to fetch total feedbacks by types.");
        }
        setIsLoading(false)
    }

    useEffect(() => {
        handleGetAverageProcessingTime();
    }, [fromDate, toDate])


    const handleFromDateChange = (value: Dayjs | null) => {
        if (value) {
            setFromDate(value);
        }
    };

    const handleToDateChange = (value: Dayjs | null) => {
        if (value) {
            setToDate(value);
        }
    };

    return (
        <AnalyticsComponentLayout
            Header={<Typography color="secondary.dark">Statestikk på gjennomsnittelig behandlingstid</Typography>}
            Main={<Typography>{processingTime==0? "Ingen tilbakemeldinger er gjennomført innenfor satt tidsperiode." : "Gjennomsnittelig behandlingstid: " +Math.round(processingTime*100)/100+ " (Antall timer)"}</Typography>}
            fromDate={fromDate}
            toDate={toDate}
            handleFromDateChange={handleFromDateChange}
            handleToDateChange={handleToDateChange}
            sidePadding={sidePadding}
        />
    );
}
export default AnalyticsProcessingTime;
