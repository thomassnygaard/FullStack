import * as React from 'react';
import {useEffect, useState} from "react";
import {
    FormControl,
    InputLabel,
    MenuItem,
    Select, SelectChangeEvent
} from "@mui/material";
import {Category, getAllCategories} from "../../../services/feedbackmanager.service";


type Props = {
    categorySelected: (categoryId: string  ) => void
}

const CategorySelect =(props : Props) => {
    const [categories, setCategories] = useState<Category[]>([]);
    const [isLoading, setIsLoading] = useState(false);


    useEffect(() => {

        async function fetchCategories() {
            setIsLoading(true)
            const result = await getAllCategories();
            const items = result.data;
            if(items.length != 0)
                setCategories(items);
            setIsLoading(false);
        }
        fetchCategories()

    }, [])

    const handleCategoryChange = (event: SelectChangeEvent<unknown>) => {
        const selectedKey = event.target.value as string;
        props.categorySelected(selectedKey);
    };


    return (
        <>
            <FormControl fullWidth><InputLabel id='category-label'>Kategori</InputLabel>
                <Select
                    labelId='category-label'
                    fullWidth
                    label="Kategori"
                    onChange={event => handleCategoryChange(event)}
                    defaultValue={0}
                >

                    <MenuItem key={0} value={0}>Ingen valgt</MenuItem>
                    {categories.map((category, index) => (

                        <MenuItem key={category.id} value={category.id}>{category.value}</MenuItem>

                    ))}
                </Select>
            </FormControl>
        </>
    );
}

export default CategorySelect;
