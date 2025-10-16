import React, {useEffect, useState} from "react";
import {downloadImages, Image} from "../../services/imagemanager.service";
import {
    Box,
    CircularProgress,
    Dialog,
    ImageList,
    ImageListItem,
    Typography
} from "@mui/material";

type Props = {
    referenceId: string
}

const ImageViewer = (props: Props) => {
    const [isLoading, setIsLoading] = useState(false)
    const [files, setFiles] = useState<(Image)[]>([]);
    const [open, setOpen] = useState(false);
    const [selectedImage, setSelectedImage] = useState<Image>();

    const handleOpen = (image : Image) => {
        setSelectedImage(image);
        setOpen(true);
    };

    const handleClose = () => {
        setOpen(false);
    };
    const handleDownloadImages = async () => {
        setIsLoading(true)

        if (props.referenceId != undefined) {

            try {
                await downloadImages(props.referenceId).then(
                    value => setFiles(value.images)
                )
            } catch (error) {
                console.log(error)
            }
        }
        setIsLoading(false)
    }

    useEffect(() => {
        handleDownloadImages();
    }, [])

    const thumbs =  files.map((image, index) => (
        <div key={index}>
            <div>

                <ImageListItem key={index} aria-label={"Vis forstørret bilde"} sx={{":hover": {cursor:'pointer' , backgroundColor:'primary.dark',filter: 'brightness(110%)'}}} onClick={() => handleOpen(image)}>

                    <img
                        width={300}
                        height={300}
                        src={image.uri}
                        alt={`Image ${index}`}
                        // Revoke data uri after image is loaded

                    />
                </ImageListItem>
                <Dialog open={open} onClose={handleClose} >
                    {selectedImage && (
                        <img src={selectedImage.uri}  />
                    )}
                </Dialog>

            </div>
        </div>
    ));

    return (

        <Box>
            {
                isLoading ?
                    <CircularProgress/> :
                    thumbs.length!=0 ?
                        <ImageList cols={2} sx={{height:'200px'}} rowHeight={164}>
                            {thumbs}
                        </ImageList>
                        :
                        <Box sx={{padding:'16px'}} justifyContent="center" display="flex" flexDirection="row" alignItems="center">
                            <Typography>Ingen vedlegg.</Typography>
                        </Box>
            }
        </Box>

    );
}

export default ImageViewer