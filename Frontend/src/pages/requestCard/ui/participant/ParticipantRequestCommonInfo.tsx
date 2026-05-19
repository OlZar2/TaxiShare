import styles from "../RequestCard.module.scss";
import { Descriptions, Image, Tooltip } from "antd";
import {
    CarOutlined,
    ClockCircleOutlined,
    DollarOutlined,
    EnvironmentOutlined,
    PictureOutlined,
    TeamOutlined,
} from "@ant-design/icons";
import { Tag } from "antd";
import dayjs from "dayjs";
import timezone from "dayjs/plugin/timezone";
import utc from "dayjs/plugin/utc";
import {
    YMap,
    YMapDefaultFeaturesLayer,
    YMapDefaultSchemeLayer,
    YMapMarker,
} from "../../../../../lib/ymaps.ts";
import { BEHAVIORS } from "@/pages/my-areas-redactor/AreasRedactor.tsx";
import { RequestType } from "@/shared/contants";
import type {RequestCardForRender} from "@/pages/requestCard/models/types";

dayjs.extend(utc);
dayjs.extend(timezone);

function formatISOdayjs(s?: string) {
    if (!s) return "Ошибка";
    return dayjs.utc(s).tz("Asia/Krasnoyarsk").format("DD.MM HH:mm");
}

type Props = {
    data: RequestCardForRender;
};

export function ParticipantRequestCommonInfo({ data }: Props) {
    const showPrice = (data.requestType == RequestType.ByDriver) || (data.driverPrice != undefined && data.driverPrice > 0)
    const hasDriver = data?.driver != undefined

    return (
        <>
            <Descriptions column={1}>
                <Descriptions.Item
                    className={`${styles.requestCardDescription} ${styles.placeDescription}`}
                    label={
                        <>
                            <Tooltip title="Место старта">
                                <EnvironmentOutlined />
                            </Tooltip>{" "}
                            Место старта
                        </>
                    }
                >
                    {data?.startPlaceTitle || "Другое"}
                </Descriptions.Item>
            </Descriptions>

            {data?.startCoordinate && (
                <div className={styles.mapPlaceContainer}>
                    <YMap
                        behaviors={BEHAVIORS}
                        location={{
                            center: [data.startCoordinate.longitude, data.startCoordinate.latitude],
                            zoom: 16,
                        }}
                        showScaleInCopyrights
                    >
                        <YMapDefaultFeaturesLayer />
                        <YMapDefaultSchemeLayer />
                        <YMapMarker
                            coordinates={[
                                data.startCoordinate.longitude,
                                data.startCoordinate.latitude,
                            ]}
                        >
                            <div
                                style={{
                                    width: 16,
                                    height: 16,
                                    borderRadius: "50%",
                                    background: "red",
                                    border: "2px solid white",
                                    boxSizing: "border-box",
                                }}
                            />
                        </YMapMarker>
                    </YMap>
                </div>
            )}

            <Descriptions column={1}>
                <Descriptions.Item
                    className={styles.requestCardDescription}
                    label={
                        <>
                            <Tooltip title="Место приезда">
                                <EnvironmentOutlined />
                            </Tooltip>{" "}
                            Место приезда
                        </>
                    }
                >
                    {data?.endPlaceTitle || "Другое"}
                </Descriptions.Item>
            </Descriptions>

            {data?.endCoordinate && (
                <div className={styles.mapPlaceContainer}>
                    <YMap
                        behaviors={BEHAVIORS}
                        location={{
                            center: [data.endCoordinate.longitude, data.endCoordinate.latitude],
                            zoom: 16,
                        }}
                        showScaleInCopyrights
                    >
                        <YMapDefaultFeaturesLayer />
                        <YMapDefaultSchemeLayer />
                        <YMapMarker
                            coordinates={[
                                data.endCoordinate.longitude,
                                data.endCoordinate.latitude,
                            ]}
                        >
                            <div
                                style={{
                                    width: 16,
                                    height: 16,
                                    borderRadius: "50%",
                                    background: "red",
                                    border: "2px solid white",
                                    boxSizing: "border-box",
                                }}
                            />
                        </YMapMarker>
                    </YMap>
                </div>
            )}

            <Descriptions column={1}>
                <Descriptions.Item
                    className={styles.requestCardDescription}
                    label={
                        <>
                            <Tooltip title="Время старта">
                                <ClockCircleOutlined />
                            </Tooltip>{" "}
                            Время старта
                        </>
                    }
                >
                    {formatISOdayjs(data?.startDate)}
                </Descriptions.Item>
            </Descriptions>

            <Descriptions column={1}>
                <Descriptions.Item
                    className={styles.requestCardDescription}
                    label={
                        <>
                            <Tooltip title="Свободных мест">
                                <TeamOutlined />
                            </Tooltip>{" "}
                            Свободных мест
                        </>
                    }
                >
                    <Tag color={(data.freeSeats - data?.participants.length) > 0 ? 'green' : 'red'}>
                        {(data?.freeSeats - data?.participants.length)}
                    </Tag>
                </Descriptions.Item>
            </Descriptions>

            {showPrice && (
                <Descriptions column={1}>
                    <Descriptions.Item
                        className={styles.requestCardDescription}
                        label={
                            <>
                                <Tooltip title="Цена за поездку">
                                    <DollarOutlined />
                                </Tooltip>{" "}
                                Цена за поездку
                            </>
                        }
                    >
                        {data.driverPrice
                            ? `${data.driverPrice}₽ (суммарно со всех участников)`
                            : "На ваше усмотрение"}
                    </Descriptions.Item>
                </Descriptions>
            )}
            {hasDriver && <Descriptions
                column={1}
            >
                <Descriptions.Item
                    className={styles.requestCardDescription}
                    label={<><Tooltip title="Модель авто">< CarOutlined /></Tooltip> Модель авто</>}
                >
                    {data.driver!.carBrand} {data.driver!.carModel}
                </Descriptions.Item>
            </Descriptions>}

            {data?.imagePath && (
                <>
                    <Descriptions column={1}>
                        <Descriptions.Item
                            className={styles.requestCardDescription}
                            label={
                                <>
                                    <Tooltip title="Фото места старта">
                                        <PictureOutlined />
                                    </Tooltip>
                                    Фото места старта
                                </>
                            }
                        >
                            <></>
                        </Descriptions.Item>
                    </Descriptions>

                    <Image width={200} alt="basic" src={data.imagePath} />
                </>
            )}
        </>
    );
}