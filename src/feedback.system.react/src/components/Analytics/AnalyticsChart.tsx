import { Typography} from "@mui/material";
import {Bar, BarChart, CartesianGrid, Legend, Tooltip, XAxis, YAxis} from "recharts";
import React, {useEffect, useState} from "react";
import {getTotalFeedbacksByTypes} from "../../services/analytics.service";
import dayjs, {Dayjs} from "dayjs";
import {COLOR} from "../../constants/colors";
import AnalyticsComponentLayout from "./AnalyticsComponentLayout";

type Props = {
    sidePadding: string
}

const AnalyticsChart = ({sidePadding} : Props) => {
    const [totalGeneral, setTotalGeneral] = useState<number>();
    const [totalFunctionality, setTotalFunctionality] = useState<number>();
    const [totalIssue, setTotalIssue] = useState<number>();
    const [fromDate, setFromDate] = useState<Dayjs>(dayjs().subtract(30, 'days'));
    const [toDate, setToDate] = useState<Dayjs>(dayjs());
    const [isLoading, setIsLoading] = useState(false);
    const [error, setError] = useState<string | undefined>();


    async function handleGetTotalFeedbacksByTypes() {
        setIsLoading(true)
        try {
            if (fromDate != null && toDate != null) {
                await getTotalFeedbacksByTypes(fromDate, toDate).then(value => {
                    setTotalGeneral(value.types.totalGeneral);
                    setTotalFunctionality(value.types.totalFunctionalities);
                    setTotalIssue(value.types.totalIssues);
                });
            }
        } catch (error) {
            console.log(error)
            setError("Failed to fetch total feedbacks by types.");
        }
        setIsLoading(false)
    }


    useEffect(() => {
        handleGetTotalFeedbacksByTypes();
    }, [fromDate, toDate])

    const data = [
        {name: 'Generelle', y: totalGeneral},
        {name: 'Ønsket funksjonaliteter', y: totalFunctionality},
        {name: 'Feilsituasjoner', y: totalIssue}
    ]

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
            Header={<Typography color="secondary.dark">Statestikk på tilbakemeldinger basert på typer</Typography>}
            Main={
                <BarChart width={700} height={250} data={data}>
                    <CartesianGrid strokeDasharray="3 3"/>
                    <XAxis dataKey="name"/>
                    <YAxis/>
                    <Tooltip/>
                    <Legend/>
                    <Bar dataKey="y" name="Tilbakemeldinger" fill={COLOR.PRIMARY_DARK}/>
                </BarChart>
            }
            fromDate={fromDate}
            toDate={toDate}
            handleFromDateChange={handleFromDateChange}
            handleToDateChange={handleToDateChange}
            sidePadding={sidePadding}
        />
    );
}

export default AnalyticsChart;
