import React, {useEffect, useState} from "react";
import dayjs, {Dayjs} from "dayjs";
import { getTrafficByTime} from "../../services/analytics.service";
import AnalyticsComponentLayout from "./AnalyticsComponentLayout";
import {Typography} from "@mui/material";

type  Props = {
    sidePadding: string
}
const AnalyticsTotalFeedbacks = ({sidePadding} : Props) => {

    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState<string | undefined>();
    const [fromDate, setFromDate] = useState<Dayjs>(dayjs().subtract(30, 'days'));
    const [toDate, setToDate] = useState<Dayjs>(dayjs());
    const [traffic, setTraffic] = useState(0)

    async function handleGetTrafficByTime() {
        setIsLoading(true)
        try {
            if (fromDate != null && toDate != null) {
                await getTrafficByTime(fromDate, toDate).then(value => {
                    setTraffic(value.traffic);
                });
            }
        } catch (error) {
            console.log(error)
            setError("Failed to fetch total feedbacks by types.");
        }
        setIsLoading(false)
    }

    useEffect(() => {
        handleGetTrafficByTime();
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

    return(

        <AnalyticsComponentLayout
            Header={<Typography color="secondary.dark">Pågang basert på tid</Typography>}
            Main={<Typography>{traffic != 0 ? "Antall tilbakemeldinger basert på tid: "+traffic : "Ingen tilbakemeldinger innenfor satt tidsperiode"}</Typography>}
            fromDate={fromDate}
            toDate={toDate}
            handleFromDateChange={handleFromDateChange}
            handleToDateChange={handleToDateChange}
            sidePadding={sidePadding}
        />

    )
}

export default AnalyticsTotalFeedbacks;