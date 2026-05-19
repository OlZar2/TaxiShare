import {useCallback, useEffect, useMemo, useState} from "react";
import {
    Button,
    Card,
    Col, Divider,
    Form,
    Row, Space, Tabs, Tag,
    Typography,
} from "antd";
import {
    BellOutlined,
    LinkOutlined,
    LogoutOutlined,
    SaveOutlined,
    SettingOutlined,
    UserOutlined
} from "@ant-design/icons";
import {useAuth} from "@/shared/auth";
import {
    fetchCarSuggestions,
    fetchLinkTg,
    fetchLinkVk,
    fetchUpdateUserAvatar,
    fetchUpdateUserInfo
} from "@/pages/profile/api/api.ts";
import {useNotification} from "@/shared/notifications";
import {fetchUploadImage, oidc} from "@/shared/api";
import {useQuery} from "@tanstack/react-query";
import {Rating} from "@/pages/profile/ui/Rating.tsx";
import {CarModelSelect} from "@/pages/profile/ui/CarModelSelect.tsx";
import {FullNameInput} from "@/pages/profile/ui/FullNameInput.tsx";
import {AvatarUpload} from "@/pages/profile/ui/AvatarUpload.tsx";
import styles from './UserProfilePage.module.scss'
import type {PushStatus} from "@/features/WebPush/model/types.ts";
import {unsubscribeWebPush} from "@/features/WebPush";
import { enablePush, getPushStatus } from "@/features/WebPush/model/enablePush";

const { Title, Text } = Typography;

type ProfileFormValues = {
    name?: string;
    surname?: string;
    photo?: string;
    carModelId?: string;
};

export function UserProfilePage() {

    const {user, refreshUserInfo, logout} = useAuth();
    const { showSuccess, showError } = useNotification();

    const [form] = Form.useForm<ProfileFormValues>();
    const [photoUrl, setPhotoUrl] = useState(user?.avatarUrl);
    const [isSaving, setIsSaving] = useState(false);
    const [uploadedImageId, setUploadedImageId] = useState<string | null | undefined>(undefined);
    const [imageUploading, setImageUploading] = useState<boolean>(false);
    const [carSearch, setCarSearch] = useState("");

    const [pushStatus, setPushStatus] = useState<PushStatus>("loading");
    const [pushLoading, setPushLoading] = useState(false);

    const { data, isFetching } = useQuery({
        queryKey: ["car-suggestions", carSearch],
        queryFn: () => fetchCarSuggestions(carSearch),
        enabled: carSearch.trim().length >= 2,
        staleTime: 1000 * 60 * 5,
    });

    const carOptions = useMemo(() => {
        const fetchedOptions =
            data?.map((car) => ({
                value: car.id,
                label: `${car.brand} ${car.model}`,
            })) ?? [];

        if (fetchedOptions.length > 0) {
            return fetchedOptions;
        }

        if (user?.car?.id) {
            form.setFieldsValue({carModelId: user?.car?.id})
            return [
                {
                    value: user?.car?.id,
                    label: `${user?.car?.brand} ${user?.car?.model}`,
                },
            ];
        }
        return [];
    }, [data, user]);

    useEffect(() => {
        if (user) {
            form.setFieldsValue({
                name: user.name,
                surname: user.surname,
            });

            setPhotoUrl(user?.avatarUrl);
        }
    }, [user, form]);

    const uploadImage = useCallback(async (file: File) => {
        setImageUploading(true);
        try {
            const id = await fetchUploadImage(file);
            setUploadedImageId(id);
            return id;
        } finally {
            setImageUploading(false);
        }
    }, []);

    const removeImage = useCallback(() => setUploadedImageId(null), []);

    const handleSubmit = async (values: ProfileFormValues) => {
        try {
            setIsSaving(true);

            const updateUserInfoPayload = {
                userId: user!.id,
                name: values.name!,
                surname: values.surname,
                carModelId: values.carModelId
            };

            await fetchUpdateUserInfo(updateUserInfoPayload);

            if(uploadedImageId !== undefined) {
                const updateUserAvatarPayload = {
                    userId: user!.id,
                    imageId: uploadedImageId,
                }
                await fetchUpdateUserAvatar(updateUserAvatarPayload);
            }

            showSuccess("Профиль успешно обновлён")


        }
        catch{
            showError("Произошла ошибка. Попробуйте еще раз")
        }
        finally {
            setIsSaving(false);
            await refreshUserInfo();
        }
    };

    useEffect(() => {
        void refreshPushStatus();
    }, [refreshPushStatus]);

    async function refreshPushStatus() {
        try {
            const status = await getPushStatus();
            setPushStatus(status.status);
        } catch {
            setPushStatus('notSubscribed');
        }
    }

    const handleTogglePush = async () => {
        try {
            setPushLoading(true);

            if (pushStatus === "subscribed") {
                const subscription = await getPushStatus();

                if (subscription.subscription != null) {
                    await unsubscribeWebPush({
                        endpoint: subscription.subscription.endpoint,
                    });
                    await subscription.subscription.unsubscribe();
                }

                showSuccess("Push-уведомления отключены");
            } else {
                await enablePush();
                showSuccess("Push-уведомления подключены");
            }

            await refreshPushStatus();
        } catch {
            showError("Не удалось изменить статус push-уведомлений");
        } finally {
            setPushLoading(false);
        }
    };

    const handleLinkTelegram = async () => {
        await fetchLinkTg();
    };

    const handleLinkVk = async () => {
        await fetchLinkVk();
    };

    async function handleLogout() {
        await logout();
        await oidc.signoutRedirect();
    }

    const pushTag =
        pushStatus === "loading" ? (
            <Tag>проверка…</Tag>
        ) : pushStatus === "subscribed" ? (
            <Tag color="green">включены</Tag>
        ) : pushStatus === "notSubscribed" ? (
            <Tag>выключены</Tag>
        ) : pushStatus === "denied" ? (
            <Tag color="red">запрещены</Tag>
        ) : (
            <Tag color="orange">не поддерживается</Tag>
        );

    const settingsButtons = [];

    if (!user?.externalProviders?.includes(1)) {
        settingsButtons.push(
            <Button
                key="tg"
                block
                size="large"
                icon={<LinkOutlined />}
                onClick={handleLinkTelegram}
            >
                Привязать Telegram
            </Button>
        );
    }

    if (!user?.externalProviders?.includes(0)) {
        settingsButtons.push(
            <Button
                key="vk"
                block
                size="large"
                icon={<LinkOutlined/>}
                onClick={handleLinkVk}
            >
                Привязать VK
            </Button>
        );
    }

    settingsButtons.push(
        <Button
            key="webPush"
            block
            size="large"
            icon={<BellOutlined />}
            disabled={pushStatus === "unsupported" || pushStatus === "loading" || pushLoading}
            loading={pushLoading}
            onClick={handleTogglePush}
            className={styles.adaptiveButton}
        >
            <Space>
                <div className={styles.pushTagContainer}>
                    <span>
                        Push-уведомления
                    </span>
                    {pushTag}
                </div>
            </Space>
        </Button>
    );

    settingsButtons.push(
        <Button
            key="logout"
            block
            danger
            size="large"
            icon={<LogoutOutlined />}
            onClick={handleLogout}
        >
            Выйти
        </Button>
    );

    const tabItems = [
        {
            key: "profile",
            label: (
                <Space>
                    <UserOutlined />
                    Профиль
                </Space>
            ),
            children: (
                <Row gutter={[32, 32]} align="middle">
                    <AvatarUpload
                        photoUrl={photoUrl}
                        uploadImage={uploadImage}
                        removeImage={removeImage}
                        imageUploading={imageUploading}
                    />

                    <Col xs={24} md={16}>
                        <Form
                            form={form}
                            layout="vertical"
                            onFinish={handleSubmit}
                        >
                            <FullNameInput user={user} />

                            <CarModelSelect
                                carOptions={carOptions}
                                setCarSearch={setCarSearch}
                                isFetching={isFetching}
                            />

                            <Rating
                                driverReviewsCount={user?.driversReviews}
                                driverRating={user?.ratingAsDriver}
                                passengerRating={user?.ratingAsPassenger}
                                passengerReviewsCount={user?.passengerReviews}
                            />

                            <Form.Item className={styles.buttonContainer}>
                                <Button
                                    type="primary"
                                    htmlType="submit"
                                    size={"large"}
                                    icon={<SaveOutlined />}
                                    loading={isSaving}
                                >
                                    Сохранить
                                </Button>
                            </Form.Item>
                        </Form>
                    </Col>
                </Row>
            ),
        },
        {
            key: "settings",
            label: (
                <Space>
                    <SettingOutlined />
                    Настройки
                </Space>
            ),
            children: (
                <div>
                    <Title level={4}>Подключения и уведомления</Title>
                    <Text type="secondary">
                        Здесь можно подключить внешние сервисы и настроить уведомления
                    </Text>

                    <Divider />

                    <Space direction="vertical" size="middle" style={{ width: "100%" }}>
                        {settingsButtons}
                    </Space>
                </div>
            ),
        },
    ];

    return (
        <div className={styles.userProfilePage}>
            <Row justify="center">
                <Col xs={24} sm={22} md={18} lg={16} xl={14}>
                    <Card className={styles.userProfileCard}>
                        <div className={styles.cardHeader}>
                            <Title level={2} style={{ color: "#fff", margin: 0 }}>
                                Профиль пользователя
                            </Title>
                            <Text style={{ color: "rgba(255,255,255,0.9)", fontSize: 16 }}>
                                Просмотр, редактирование и настройки аккаунта
                            </Text>
                        </div>

                        <div className={styles.innerContainer}>
                            <Card className={styles.innerCard}>
                                <Tabs
                                    defaultActiveKey="profile"
                                    items={tabItems}
                                />
                            </Card>
                        </div>
                    </Card>
                </Col>
            </Row>
        </div>
    );
}
