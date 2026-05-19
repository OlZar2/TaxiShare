import styles from "../RequestCard.module.scss";
import { Alert, Button, Divider } from "antd";
import { UserOutlined } from "@ant-design/icons";
import { CarSeatPicker } from "@/features/CarSeatPicker/CarSeatPicker.tsx";
import SeatIcon from "@/shared/assets/seat.png";
import { RequestType } from "@/shared/contants";
import { RequestByDriverWarning } from "@/pages/requestCard/ui/RequestByDriverWarning.tsx";

type Props = {
    data: any;
    pickedSeats: number[];
    setPickedSeats: (seats: number[]) => void;
    joinError: string | null;
    joinErrorHeader: string | null;
    joinPending: boolean;
    onJoinClick: () => void;
};

export function PassengerRequestSection({
                                            data,
                                            pickedSeats,
                                            setPickedSeats,
                                            joinError,
                                            joinErrorHeader,
                                            joinPending,
                                            onJoinClick,
                                        }: Props) {
    const needSeatPick = !!data?.isSeatsFeatureEnabled;

    return (
        <>
            {needSeatPick && (
                <>
                    <Divider />
                    <h4
                        style={{
                            marginBottom: 8,
                            display: "flex",
                            alignItems: "center",
                            gap: 8,
                        }}
                    >
                        <img style={{ width: 14, height: 14 }} src={SeatIcon} />
                        Выберите место
                    </h4>

                    <CarSeatPicker
                        maxSelected={1}
                        value={pickedSeats}
                        onChange={setPickedSeats}
                        occupiedSeats={data?.occupiedSeatsByParticipants?.concat(
                            data.occupiedSeatsByLeader!
                        )}
                    />
                </>
            )}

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
                    <UserOutlined /> Участники
                </h4>
                <p className={styles.subInfo}>
                    Присоединитесь к заявке чтобы узнать участников
                </p>
            </div>

            <Divider className={styles.requestCardDivider} />

            {data?.requestType === RequestType.ByDriver && <RequestByDriverWarning />}

            {joinError && (
                <Alert
                    type="error"
                    showIcon
                    message={joinErrorHeader}
                    description={joinError}
                    className={styles.errorAlert}
                />
            )}

            <div className={styles.requestCardButtons}>
                <Button
                    loading={joinPending}
                    onClick={onJoinClick}
                    type="primary"
                    htmlType="button"
                    color="green"
                    variant="solid"
                >
                    Присоединиться
                </Button>
            </div>
        </>
    );
}