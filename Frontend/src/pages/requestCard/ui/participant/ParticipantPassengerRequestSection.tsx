import SteeringIcon from "@/shared/assets/steering.png";
import {ParticipantTag} from "@/pages/requestCard/ui/ParticipantTag.tsx";
import {Button, Divider} from "antd";
import styles from "@/pages/requestCard/ui/RequestCard.module.scss";
import {UserOutlined} from "@ant-design/icons";
import {RequestType} from "@/shared/contants";
import {CarSeatPicker} from "@/features/CarSeatPicker/CarSeatPicker.tsx";
import {RequestByDriverWarning} from "@/pages/requestCard/ui/RequestByDriverWarning.tsx";
import type {RequestCardForRender} from "@/pages/requestCard/models/types";
import type {userType} from "@/pages/requestCard/ui/RequestCardAsParticipant.tsx";
import LeaderIcon from "@/shared/assets/award.png";
import {useAuth} from "@/shared/auth";

type Props = {
    data: RequestCardForRender | undefined
    onUserClick: (userId: string, popupUserType: userType) => void;
    removingParticipantId: string | null;
    onKickClick: (userId: string) => void
    isLeaving: boolean;
    onLeaveClick: () => void;
    onDriverLeaveClick: (userId: string) => void;
};

export function ParticipantPassengerRequestSection({
                                                       data,
                                                       onUserClick,
                                                       removingParticipantId,
                                                       onKickClick,
                                                       isLeaving,
                                                       onLeaveClick,
                                                       onDriverLeaveClick}: Props) {
    const {user} = useAuth();

    const isLeader = user?.id === data?.leader?.id;

    const leaderTooltip = {
        tooltipIcon: LeaderIcon,
        tooltipText: "Лидер заявки. Свяжитесь с ним для уточнения деталей",
        tooltipClassname: styles.leaderTooltip
    }
    const driverTooltips = data?.requestType == RequestType.ByDriver ? [
        {
            tooltipIcon: SteeringIcon,
            tooltipText: "Водитель заявки",
            tooltipClassname: styles.driverTooltip
        },
        leaderTooltip
    ] : [
        {
            tooltipIcon: SteeringIcon,
            tooltipText: "Водитель заказа",
            tooltipClassname: styles.driverTooltip
        }
    ]

    function onLeaveButtonClick() {
        if(data?.driver?.id == user?.id && data?.requestType != RequestType.ByDriver) {
            onDriverLeaveClick(user!.id)
        }
        else{
            onLeaveClick()
        }
    }

    return (
        <>
            {data?.driver && <>
                <div>
                    <h4 style={{marginBottom: 8, display: 'flex', alignItems: 'center', gap: 8}}>
                        <img style={{width: 14, height: 14}} src={SteeringIcon}/> Водитель
                    </h4>
                    <ParticipantTag
                        showRemoveConfirmation={true}
                        onClick={() => onUserClick(data?.driver!.id, "driver")}
                        participant={data.driver}
                        tooltips={driverTooltips}
                        requestId={data.id}
                        showRateElement={!data.isActive && user?.id != data.driver.id}
                        showKickButton={isLeader && data?.isActive && data.driver.id != user?.id}
                        onKickClick={() => onDriverLeaveClick(data?.driver!.id)}
                    />
                </div>
                <Divider className={styles.requestCardDivider}/>
            </>}

        <h4 style={{marginBottom: 8, display: 'flex', alignItems: 'center', gap: 8}}>
            <UserOutlined/> Участники
        </h4>
        {!data?.isSeatsFeatureEnabled && <div>
            <div className={styles.participantsContainer}>
                {data?.participantsWithLeader
                    .filter(p => !p.isLeader &&
                        data?.requestType == RequestType.ByDriver ||
                        data?.requestType == RequestType.ByUser)
                    .map((p, i) => {
                        const isRemovingThis = removingParticipantId == p.id;
                        const showKickClick = isLeader && p.id !== data.leader.id && data?.isActive;
                        return (
                            p.isLeader && data?.requestType != RequestType.ByDriver ?
                                <ParticipantTag
                                    onClick={() => onUserClick(p.id, "passenger")}
                                    participant={p}
                                    tooltips={[
                                        leaderTooltip
                                    ]}
                                    key={i}
                                    requestId={data.id}
                                    showRateElement={!data.isActive && user?.id != p.id}
                                /> :
                                <ParticipantTag
                                    onClick={() => onUserClick(p.id, "passenger")}
                                    participant={p}
                                    isRemovingThis={isRemovingThis}
                                    showKickButton={showKickClick}
                                    onKickClick={() => {
                                        if (isRemovingThis) return;
                                        onKickClick(p.id);
                                    }}
                                    showRateElement={!data.isActive && user?.id != p.id}
                                    key={i}
                                    requestId={data.id}
                                />
                        );
                    })}
            </div>
        </div>}

        {data?.isSeatsFeatureEnabled && <CarSeatPicker
            maxSelected={1}
            isActive={false}
            leader={data?.leader}
            participants={data?.participants}
            occupiedSeatsByLeader={data?.occupiedSeatsByLeader}
            requestId={data?.id}
            showKickButton={isLeader && data?.isActive}
            showRateElement={!data.isActive}
            currentUserId={user?.id}
        />}
        <Divider/>

        {data?.requestType == RequestType.ByDriver && <RequestByDriverWarning/>}
        {data?.isActive ? <div className={styles.requestCardButtons}>
            <Button
                loading={isLeaving}
                onClick={onLeaveButtonClick}
                type="primary"
                htmlType="submit"
                color="red"
                variant="solid">
                Отменить участие
            </Button>
        </div> : <p className={styles.buttonText}>Данная заявка заверешена. Вы не можете ей управлять</p>}
        </>
    )
}