import styles from "../RequestCard.module.scss";
import {Alert, Button, Divider, List, Select, Tag} from "antd";
import { CarOutlined } from "@ant-design/icons";
import { useMemo, useState } from "react";
import type {RequestDriverCandidate} from "@/pages/requestCard/models/types";
import {useAuth} from "@/shared/auth";

type SortType =
    | "priceAsc"
    | "priceDesc"
    | "ratingDesc"
    | "ratingAsc";

type Props = {
    driverResponses?: RequestDriverCandidate[];
    onRespondClick?: () => void;
    onCancelRespondClick?: (userId: string) => void;
    isForLeader: boolean;
    showResponseButton: boolean;
    onChoseClick?: (userId: string) => void;
    isInCandidate?: boolean;
    choosingParticipantId: string | null;
    joinError?: string | null;
    joinErrorHeader?: string | null;
};

export function DriverResponsesSection({
                                           driverResponses,
                                           onRespondClick,
                                           onCancelRespondClick,
                                           isForLeader,
                                           showResponseButton,
                                           onChoseClick,
                                           isInCandidate,
                                           choosingParticipantId,
                                           joinError,
                                           joinErrorHeader,
                                       }: Props) {
    const [sortType, setSortType] = useState<SortType>("priceAsc");
    const {user} = useAuth();

    const sortedDrivers = useMemo(() => {
        const items = driverResponses != undefined ? [...driverResponses] : [];

        const compareBySortType = (a: RequestDriverCandidate, b: RequestDriverCandidate) => {
            switch (sortType) {
                case "priceAsc":
                    return a.price - b.price;
                case "priceDesc":
                    return b.price - a.price;
                case "ratingDesc":
                    return (b.rating ?? 5) - (a.rating ?? 5);
                case "ratingAsc":
                    return (a.rating ?? 5) - (b.rating ?? 5);
                default:
                    return 0;
            }
        };

        return items.sort((a, b) => {
            if (a.isMe && !b.isMe) return -1;
            if (!a.isMe && b.isMe) return 1;

            return compareBySortType(a, b);
        });
    }, [driverResponses, sortType]);

    return (
        <>
            <Divider className={styles.requestCardDivider} />

            <div>
                <h4
                    style={{
                        marginBottom: 8,
                        display: "flex",
                        alignItems: "center",
                        gap: 8,
                    }}
                >
                    <CarOutlined /> Откликнувшиеся водители
                </h4>

                <p className={styles.subInfo}>
                    Личные данные скрыты. Показана только модель машины и предложенная цена.
                    Исполнителем заявки станет водитель, выбранный лидером.
                </p>
            </div>

            <div style={{ marginTop: 12, marginBottom: 12 }}>
                <Select<SortType>
                    value={sortType}
                    onChange={setSortType}
                    style={{ width: 260 }}
                    options={[
                        { value: "priceAsc", label: "Сначала дешевле" },
                        { value: "priceDesc", label: "Сначала дороже" },
                        { value: "ratingDesc", label: "Сначала высокий рейтинг" },
                        { value: "ratingAsc", label: "Сначала низкий рейтинг" },
                    ]}
                />
            </div>

            <List
                dataSource={sortedDrivers}
                locale={{ emptyText: "Пока нет откликов от водителей" }}
                renderItem={(driver, index) => {
                    return (
                        <List.Item>
                            <div
                                style={{
                                    width: "100%",
                                    display: "flex",
                                    justifyContent: "space-between",
                                    alignItems: "center",
                                    gap: 16,
                                    flexWrap: "wrap",
                                }}
                            >
                                <div>
                                    {driver.firstName && driver.secondName ? (
                                        <div
                                            style={{
                                                fontWeight: 600,
                                                display: "flex",
                                                alignItems: "center",
                                                gap: 8,
                                                flexWrap: "wrap",
                                            }}
                                        >
            <span>
                {driver.firstName} {driver.secondName}
            </span>

                                            {driver.isMe && (
                                                <Tag color="green" style={{ margin: 0 }}>
                                                    Это вы
                                                </Tag>
                                            )}
                                        </div>
                                    ) : (
                                        <div
                                            style={{
                                                fontWeight: 600,
                                                display: "flex",
                                                alignItems: "center",
                                                gap: 8,
                                                flexWrap: "wrap",
                                            }}
                                        >
                                            <span>Водитель {index + 1}</span>

                                            {driver.isMe && (
                                                <Tag color="green" style={{ margin: 0 }}>
                                                    Это вы
                                                </Tag>
                                            )}
                                        </div>
                                    )}

                                    <div style={{ color: "#888" }}>
                                        Машина: {driver.car.brand} {driver.car.model}
                                    </div>

                                    <div style={{ color: "#888" }}>
                                        Рейтинг: {driver.rating ?? 5}⭐
                                    </div>
                                </div>

                                <div
                                    style={{
                                        display: "flex",
                                        alignItems: "center",
                                        gap: 12,
                                        flexWrap: "wrap",
                                    }}
                                >
                                    <Tag color="blue" style={{ fontSize: 14, margin: 0 }}>
                                        {driver.price} ₽
                                    </Tag>

                                    {isForLeader && (
                                        <Button
                                            type={"primary"}
                                            htmlType="button"
                                            onClick={() => onChoseClick!(driver.id)}
                                            loading={choosingParticipantId != null}
                                            disabled={choosingParticipantId != null}
                                        >
                                            Выбрать исполнителем
                                        </Button>
                                    )}
                                </div>
                            </div>
                        </List.Item>
                    );
                }}
            />

            <Divider className={styles.requestCardDivider} />

            {joinError && (
                <Alert
                    type="error"
                    showIcon
                    message={joinErrorHeader}
                    description={joinError}
                    className={styles.errorAlert}
                />
            )}
            {showResponseButton && <div className={styles.requestCardButtons}>
                <Button
                    onClick={onRespondClick}
                    disabled={false}
                    variant="solid"
                    color="green"
                >
                    Откликнуться как водитель
                </Button>
            </div>}
            {isInCandidate && onCancelRespondClick && <div className={styles.driverCandidatesButtons}>
                <Button
                    onClick={() => onCancelRespondClick(user!.id)}
                    variant="solid"
                    disabled={false}
                    color="red"
                >
                    Отменить отклик
                </Button>
                <Button
                    onClick={onRespondClick}
                    variant="solid"
                    disabled={false}
                >
                    Изменить цену
                </Button>
            </div>}
        </>
    );
}