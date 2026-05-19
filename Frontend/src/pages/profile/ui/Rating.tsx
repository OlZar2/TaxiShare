import {Col, Rate, Row, Space, Typography} from "antd";
import {CarOutlined, UserOutlined} from "@ant-design/icons";

const { Text } = Typography;

export interface RatingProps {
    passengerRating?: number;
    driverRating?: number;
    passengerReviewsCount?: number;
    driverReviewsCount?: number;
}

export function Rating({passengerRating, driverRating, passengerReviewsCount, driverReviewsCount}: RatingProps) {
    return (<Row gutter={[16, 60]}>
        <Col xs={24} sm={24} md={24} lg={12}>
            <div
                style={{
                    padding: 20,
                    borderRadius: 16,
                    background: "linear-gradient(135deg, #e6f4ff 0%, #ffffff 100%)",
                    border: "1px solid #d6e4ff",
                    height: "100%",
                }}
            >
                <Space direction="vertical" size={12} style={{ width: "100%" }}>
                    <Space align="center">
                        <UserOutlined style={{ fontSize: 22, color: "#1677ff" }} />
                    </Space>

                    <Space align="center">
                        <Text strong style={{ fontSize: 18 }}>
                            Пассажир
                        </Text>
                    </Space>

                    {passengerRating && passengerReviewsCount ? <>
                        <Space align="center" size="middle">
                            <Text style={{fontSize: 28, fontWeight: 700}}>
                                {Math.round(passengerRating * 100) / 100}
                            </Text>
                        </Space>

                        <Space align="center" size="middle">
                            <Rate style={{fontSize: 16}} allowHalf disabled value={passengerRating}/>
                        </Space>

                        <Text type="secondary">На основе {passengerReviewsCount} отзывов</Text>
                    </> : <Text type="secondary">Нет оценок</Text>}
                </Space>
            </div>
        </Col>

        <Col xs={24} sm={24} md={24} lg={12}>
            <div
                style={{
                    padding: 20,
                    borderRadius: 16,
                    background: "linear-gradient(135deg, #f6ffed 0%, #ffffff 100%)",
                    border: "1px solid #d9f7be",
                    height: "100%",
                }}
            >
                <Space direction="vertical" size={12} style={{ width: "100%" }}>
                    <Space align="center">
                        <CarOutlined style={{ fontSize: 22, color: "#52c41a" }} />
                    </Space>

                    <Space align="center">
                        <Text strong style={{ fontSize: 18 }}>
                            Водитель
                        </Text>
                    </Space>

                    {driverRating && driverReviewsCount ?
                        <>
                            <Space align="center" size="middle">
                                <Text style={{fontSize: 28, fontWeight: 700}}>
                                    {Math.round(driverRating * 100) / 100}
                                </Text>
                            </Space>

                            <Space>
                                <Rate style={{fontSize: 16}} allowHalf disabled value={driverRating}/>
                            </Space>

                            <Text type="secondary">На основе {driverReviewsCount} отзывов</Text>
                        </> : <Text type="secondary">Нет оценок</Text>
                    }
                </Space>
            </div>
        </Col>
    </Row>)
}