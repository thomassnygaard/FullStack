import {useEffect, useMemo, useState} from "react";
import {useDropzone} from "react-dropzone";
import React from "react";
import {ImageList, ImageListItem, Typography} from "@mui/material";
import {COLOR} from "../../constants/colors";
import {uploadImages} from "../../services/imagemanager.service";
import Box from "@mui/material/Box";
import {Verified} from "@mui/icons-material";

type Props = {
    onSubmit: () => void,
    referenceId: string,
    upload: boolean
}

const baseStyle: React.CSSProperties = {
    flex: 1,
    display: 'flex',
    flexDirection: 'column',
    alignItems: 'center',
    padding: '20px',
    borderWidth: 2,
    borderRadius: 2,
    borderColor: COLOR.TERTIARY_LIGHT,
    cursor:'pointer',
    borderStyle: 'dashed',
    backgroundColor: COLOR.SECONDARY_MAIN,
    color: '#bdbdbd',
    outline: 'none',
    transition: 'border .24s ease-in-out'
};

const focusedStyle: React.CSSProperties = {
    borderColor: COLOR.TERTIARY_DARK
};

const acceptStyle: React.CSSProperties = {
    borderColor: COLOR.PRIMARY_DARK
};

const rejectStyle: React.CSSProperties = {
    borderColor: '#ff1744'
};


const ImageUploader = (props: Props) => {
    const [isLoading, setIsLoading] = useState(false);
    const [files, setFiles] = useState<(File & { preview: string })[]>([]);
    const [submitted, setSubmitted] = useState(false);

    const {getRootProps, getInputProps, isFocused, isDragAccept, isDragReject} = useDropzone(
        {
            accept: {
                'image/*': []
            },
            onDrop: (acceptedFiles: File[]) => {
                setFiles(acceptedFiles.map(file => Object.assign(file, {
                    preview: URL.createObjectURL(file),
                })));
            }

        });

    const style = useMemo(() => ({
        ...baseStyle,
        ...(isFocused ? focusedStyle : {}),
        ...(isDragAccept ? acceptStyle : {}),
        ...(isDragReject ? rejectStyle : {})
    }), [
        isFocused,
        isDragAccept,
        isDragReject
    ]);

    const handleSubmitImages = async () => {
        setIsLoading(true)

        if (props.referenceId != undefined) {


            const form = new FormData();
            const referenceId = props.referenceId;

            form.append('ReferenceId', referenceId);
            files.forEach(file => {
                form.append('Files', file);
            });

            try {
                const result = await uploadImages(form)

                if (result.succeeded) {
                    props.onSubmit();
                }
            } catch (error) {

            }
        }
        setIsLoading(false)
    }

    useEffect(() => {

            if(props.referenceId != "") {
                if(props.upload) {
                    handleSubmitImages();
                }

            }
    }, [props.referenceId, props.upload])


    const thumbs = files.map(file => (
        <div key={file.name}>
            <div>
                <ImageListItem key={file.name}>
                    <img
                        src={file.preview}
                        width={300}
                        height={300}
                        // Revoke data uri after image is loaded
                        onLoad={() => {
                            URL.revokeObjectURL(file.preview)
                        }}
                    />
                </ImageListItem>
            </div>
        </div>
    ));

    useEffect(() => {
        // Make sure to revoke the data uris to avoid memory leaks, will run on unmount
        return () => files.forEach(file => URL.revokeObjectURL(file.preview));
    }, []);

    return (
        <section className="container">
            <div {...getRootProps({style})}>
                <input {...getInputProps()}/>
                <Typography>Legg til bilder her</Typography>

            </div>
            <aside>
                <ImageList cols={2} rowHeight={164}>

                    {thumbs}
                </ImageList>
            </aside>
            {submitted ?
                <Box display="flex" flexDirection="row" justifyContent="center" columnGap={1} sx={{p: '16px'}}>
                    <Typography sx={{color: 'primary.main'}}>Bilder sendt inn.</Typography>
                    <Verified sx={{color: 'primary.main'}}/>
                </Box>
                : null
            }
        </section>
    )
}

export default ImageUploader;