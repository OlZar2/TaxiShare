import { Alert, Avatar, Col, Modal, Row, Space, Spin, Tag, Typography } from "antd";
import { CarOutlined, StarFilled, UserOutlined } from "@ant-design/icons";
import { useQuery } from "@tanstack/react-query";
import { fetchUserInfo } from "@/features/UserPopup/api/api.ts";

type UserInfoModalProps = {
    userId: string;
    open: boolean;
    onClose: () => void;
    popupType: "driver" | "passenger";
};

const { Title, Text } = Typography;

export function UserPopup({
                              userId,
                              open,
                              onClose,
                              popupType,
                          }: UserInfoModalProps) {
    const { isPending, isError, data, error } = useQuery({
        queryKey: ["user-card", userId],
        queryFn: async ({ queryKey: [, id] }) => {
            return await fetchUserInfo(id!);
        },
        staleTime: 0,
        enabled: open && !!userId,
    });

    const ratingLabel =
        popupType === "driver" ? "Оценка как водителя" : "Оценка как пассажира";
    const rating =
        popupType === "driver"
            ? data?.ratingAsDriver
            : data?.ratingAsPassenger;

    const ridesCountLabel =
        popupType === "driver" ? "Поездок водителем" : "Поездок пассажиром";
    const rides =
        popupType === "driver"
            ? data?.ridesAsDriver
            : data?.ridesAsPassenger;

    const fullName = [data?.name, data?.surname].filter(Boolean).join(" ");

    return (
        <Modal
            open={open}
            onCancel={onClose}
            footer={null}
            title="Информация о пользователе"
            centered
        >
            {isPending ? (
                <div style={{ display: "flex", justifyContent: "center", padding: "40px 0" }}>
                    <Spin size="large" />
                </div>
            ) : isError ? (
                <Alert
                    type="error"
                    message="Не удалось загрузить информацию о пользователе"
                    description={
                        error instanceof Error
                            ? error.message
                            : "Попробуйте снова позже"
                    }
                    showIcon
                />
            ) : (
                <Row gutter={[16, 16]} align="middle">
                    <Col>
                        <Avatar
                            size={88}
                            src={data?.avatarUrl}
                            icon={!data?.avatarUrl ? <UserOutlined /> : undefined}
                        />
                    </Col>

                    <Col flex="auto">
                        <Space direction="vertical" size={4}>
                            <Title level={4} style={{ margin: 0 }}>
                                {fullName || "Пользователь"}
                            </Title>

                            {data?.car && (
                                <Text type="secondary">
                                    <CarOutlined style={{ marginRight: 8 }} />
                                    {data.car.brand} {data.car.model}
                                </Text>
                            )}

                            <div>
                                <Tag color="gold" style={{ padding: "4px 10px" }}>
                                    <StarFilled style={{ marginRight: 6 }} />
                                    {ratingLabel}:{" "}
                                    {rating != null ? Math.round(rating * 100) / 100 : "Нет оценки"}
                                </Tag>
                                <Tag color="green" style={{ padding: "4px 10px" }}>
                                    {ridesCountLabel}:{" "}
                                    {rides != null ? rides : "Нет поездок"}
                                </Tag>
                            </div>
                        </Space>
                    </Col>
                </Row>
            )}
        </Modal>
    );
}