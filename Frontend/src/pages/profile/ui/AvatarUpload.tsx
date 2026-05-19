import { Avatar, Button, Col, Upload } from "antd";
import { CameraOutlined, UserOutlined } from "@ant-design/icons";
import { useEffect, useState } from "react";

interface AvatarUploadProps {
    photoUrl: string | undefined;
    uploadImage: (file: File) => Promise<string>;
    removeImage: () => void;
    imageUploading: boolean;
}

export function AvatarUpload({
                                 photoUrl,
                                 uploadImage,
                                 imageUploading,
                             }: AvatarUploadProps) {
    const [previewUrl, setPreviewUrl] = useState<string | undefined>(photoUrl);
    const [objectUrl, setObjectUrl] = useState<string | null>(null);

    useEffect(() => {
        setPreviewUrl(photoUrl);
    }, [photoUrl]);

    useEffect(() => {
        return () => {
            if (objectUrl) {
                URL.revokeObjectURL(objectUrl);
            }
        };
    }, [objectUrl]);

    return (
        <Col xs={24} md={8}>
            <div
                style={{
                    display: "flex",
                    flexDirection: "column",
                    alignItems: "center",
                    gap: 16,
                }}
            >
                <Avatar
                    size={140}
                    src={previewUrl}
                    icon={!previewUrl ? <UserOutlined /> : undefined}
                />

                <Upload
                    accept="image/*"
                    showUploadList={false}
                    customRequest={async ({ file, onSuccess, onError }) => {
                        const selectedFile = file as File;

                        if (objectUrl) {
                            URL.revokeObjectURL(objectUrl);
                        }

                        const localObjectUrl = URL.createObjectURL(selectedFile);
                        setObjectUrl(localObjectUrl);
                        setPreviewUrl(localObjectUrl);

                        try {
                            const id = await uploadImage(selectedFile);
                            onSuccess?.(id as any);
                        } catch (e) {
                            setPreviewUrl(photoUrl);
                            onError?.(e as any);
                        }
                    }}
                >
                    <Button icon={<CameraOutlined />} size="large" loading={imageUploading}>
                        Изменить фото
                    </Button>
                </Upload>
            </div>
        </Col>
    );
}