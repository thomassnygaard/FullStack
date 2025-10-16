import React, {useEffect, useState} from "react";

import useUser from "../../../shared/hooks/useUser";
import {Category, getCategories} from "../../../services/feedbackmanager.service";
import {DataGrid, GridColDef} from "@mui/x-data-grid";
import {Box, Typography} from "@mui/material";
import CategoryAddDialog from "./CategoryAddDialog";

const columns: GridColDef[] = [
    {
        field: 'value',
        headerName: 'Kategori',
        editable: false,
        flex: 1,
    },
];


const CategoryTable = () => {
    const [isLoading, setIsLoading] = useState(false);
    const [categories, setCategories] = useState<Category[]>();
    const [maxPage, setMaxPage] = useState(0);
    const [totalCount, setTotalCount] = useState(0);
    const [error, setError] = useState<string | undefined>();
    const [categoryUpdated, setCategoryUpdated] = useState(false);
    const {user} = useUser();

    const [paginationModel, setPaginationModel] = React.useState({
        page: 0,
        pageSize: 5,
    });

    const handleCategoryAdded = () => {
        setCategoryUpdated(!categoryUpdated)
    }

    useEffect(() => {
        if(categoryUpdated) {
            handleGetCategories()
        }
    }, [categoryUpdated])

    async function handleGetCategories() {
        setIsLoading(true)
        try {
            console.log(paginationModel.page)
            await getCategories().then(value => {
                setCategories(value.data.items);
                setMaxPage(value.data.totalPages)
                setTotalCount(value.data.totalCount)
            });
        } catch (error) {
            console.log(error)
            setError("Failed to fetch categories");
        }
        setIsLoading(false)
    }
    useEffect(() => {
        handleGetCategories();
    }, [paginationModel])


    return(
        <div >
            {categories?

                <Box>

                                <Typography fontSize={40} fontWeight={"bold"}>Legge til kategorier.</Typography>
                                <Typography fontSize={25} >På denne siden kan du legge til nye kategorier i tilbakemeldingssystemet.</Typography>


                    <Box sx={{width:'100%'}}>
                        <CategoryAddDialog onCategorySubmit={handleCategoryAdded}/>

                    </Box>
                    <DataGrid
                        sx={{borderRadius:2}}
                        rowCount={totalCount}
                        loading={isLoading}
                        columns={columns}
                        rows={categories}
                        onPaginationModelChange={setPaginationModel}
                        paginationMode="server"
                        paginationModel={paginationModel}/>
                </Box>

                : null}
        </div>
    );
}

export default CategoryTable;