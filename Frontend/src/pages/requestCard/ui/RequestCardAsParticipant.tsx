import styles from "./RequestCard.module.scss"
import {Button, Card, Descriptions, Divider, Image, Tag, Tooltip} from "antd";
import {useNavigate, useParams} from "react-router-dom";
import {useMutation, useQuery, useQueryClient} from "@tanstack/react-query";
import {
    fetchDeleteParticipant,
    fetchRequestCardWithParticipants
} from "@/pages/requestCard/api/client.ts";
import {
    CarOutlined,
    ClockCircleOutlined, DollarOutlined,
    EnvironmentOutlined,
    PictureOutlined,
    TeamOutlined,
    UserOutlined
} from "@ant-design/icons";
import LeaderIcon from "@/shared/assets/award.png";
import {useAuth} from "@/shared/auth";
import {useNotification} from "@/shared/notifications";
import dayjs from "dayjs";
import timezone from "dayjs/plugin/timezone";
import {YMap, YMapDefaultFeaturesLayer, YMapDefaultSchemeLayer, YMapMarker} from "../../../../lib/ymaps.ts";
import {BEHAVIORS} from "@/pages/my-areas-redactor/AreasRedactor.tsx";
import {useState} from "react";
import {CarSeatPicker} from "@/features/CarSeatPicker/CarSeatPicker.tsx";
import {RequestType} from "@/shared/contants";
import type {RequestCardForRender, RequestCardWithParticipants} from "@/pages/requestCard/models/types";
import {ParticipantTag} from "@/pages/requestCard/ui/ParticipantTag.tsx";
import {RequestByDriverWarning} from "@/pages/requestCard/ui/RequestByDriverWarning.tsx";
import SteeringIcon from "@/shared/assets/steering.png";

dayjs.extend(timezone);

function formatISOdayjs(s: string) {
    return dayjs.utc(s).tz('Asia/Krasnoyarsk').format('DD.MM HH:mm');
}

export type userType = "driver" | "passenger";

export function RequestCardAsParticipant(){
    const queryClient = useQueryClient();
    const { requestId } = useParams();
    const { isPending, isError, data, error } = useQuery({
        queryKey: ['requestCardWithParticipants', requestId],
        queryFn: ({ queryKey: [, id] }) => fetchRequestCardWithParticipants(id!),
        enabled: !!requestId,
        staleTime: 0,
        select: (card: RequestCardWithParticipants) : RequestCardForRender =>
        ({
            ...card,
            isActive: dayjs.utc(card.startDate).isAfter(dayjs.utc()),
            participantsWithLeader: [
                ...(card?.leader ? [{ ...card.leader, isLeader: true }] : []),
                ...(card?.participants ?? []).map(p => ({ ...p, isLeader: false })),
            ],
        }),
    });
    const {user} = useAuth();
    const { showSuccess, showError } = useNotification();
    const navigate = useNavigate();
    const [removingParticipantId, setRemovingParticipantId] = useState<string | null>(null);

    const isLeader = user?.id === data?.leader?.id;

    const leaveMutation = useMutation({
        mutationFn: () => fetchDeleteParticipant(requestId!, user!.id),
        onError: () => showError("Ошибка", "Не удалось исключить/выйти из заявки. Попробуйте позже"),
        onSuccess: async () => {
            await onLeaveSuccess();
        },
    });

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

    const kickMutation = useMutation({
        mutationFn: (participantId: string) => fetchDeleteParticipant(requestId!, participantId),

        onMutate: (participantId) => {
            setRemovingParticipantId(participantId);
        },

        onSettled: () => {
            setRemovingParticipantId(null);
        },

        onError: () => showError("Ошибка", "Не удалось исключить пользователя. Попробуйте позже"),

        onSuccess: async () => {
            showSuccess("Успех", "Пользователь исключён из заявки");

            await queryClient.invalidateQueries({ queryKey: ["requestCardWithParticipants", requestId] });
            await queryClient.invalidateQueries({ queryKey: ["requestCard", requestId] });
            await queryClient.invalidateQueries({ queryKey: ["isInRequest", requestId] });
        },
    });

    function onLeaveClick(){
        leaveMutation.mutate();
    }

    async function onLeaveSuccess(){
        navigate("/");
        showSuccess("Успех", "Вы вышли из заявки");
        await queryClient.invalidateQueries({ queryKey: ['isInRequest', requestId] });

        await queryClient.invalidateQueries({
            queryKey: ['requestCard', requestId],
        });

        await queryClient.cancelQueries({ queryKey: ['requestCardWithParticipants', requestId] });
        queryClient.removeQueries({ queryKey: ['requestCardWithParticipants', requestId] });

        await queryClient.cancelQueries({ queryKey: ['isInRequest', requestId] });
        queryClient.removeQueries({ queryKey: ['isInRequest', requestId] });
    }

    if (isPending) {
        return <div className={styles.skeletonCard}></div>
    }

    if (isError) {
        return <span>Error: {error.message}</span>
    }

    return (
        <>
            <div className={styles.cardContainer}>
                <Card
                    title={<span>Заявка №{requestId}</span>}
                    className={styles.requestFormCard}
                >
                    <Descriptions
                        column={1}
                    >
                        <Descriptions.Item
                            className={styles.requestCardDescription}
                            label={<><Tooltip title="Место старта"><EnvironmentOutlined /></Tooltip> Место старта</>}
                        >
                            {data?.startPlaceTitle || 'Другое'}
                        </Descriptions.Item>
                    </Descriptions>
                    {data?.startCoordinate && <div className={styles.mapPlaceContainer}>
                        <YMap
                            behaviors={BEHAVIORS}
                            location={{center: [data.startCoordinate.longitude, data.startCoordinate.latitude], zoom: 16}}
                            showScaleInCopyrights
                        >
                            <YMapDefaultFeaturesLayer/>
                            <YMapDefaultSchemeLayer/>

                            <YMapMarker
                                coordinates={
                                    [data.startCoordinate.longitude, data.startCoordinate.latitude]
                                }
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
                    </div>}
                        <Descriptions
                            column={1}
                        >
                            <Descriptions.Item
                                className={styles.requestCardDescription}
                                label={<><Tooltip title="Место приезда"><EnvironmentOutlined /></Tooltip> Место приезда</>}
                            >
                                {data?.endPlaceTitle || 'Другое'}
                            </Descriptions.Item>
                        </Descriptions>
                    {data.endCoordinate && <div className={styles.mapPlaceContainer}>
                        <YMap
                            behaviors={BEHAVIORS}
                            location={{center: [data.endCoordinate.longitude, data.endCoordinate.latitude], zoom: 16}}
                            showScaleInCopyrights
                        >
                            <YMapDefaultFeaturesLayer/>
                            <YMapDefaultSchemeLayer/>

                            <YMapMarker
                                coordinates={
                                    [data.endCoordinate.longitude, data.endCoordinate.latitude]
                                }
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
                    </div>}
                    <Descriptions
                        column={1}
                    >
                        <Descriptions.Item
                            className={styles.requestCardDescription}
                            label={<><Tooltip title="Время старта"><ClockCircleOutlined /></Tooltip> Время старта</>}
                        >
                            {formatISOdayjs(data?.startDate) || 'Ошибка'}
                        </Descriptions.Item>
                    </Descriptions>
                    <Descriptions
                        column={1}
                    >
                        <Descriptions.Item
                            className={styles.requestCardDescription}
                            label={<><Tooltip title="Свободных мест"><TeamOutlined /></Tooltip> Свободных мест</>}
                        >
                            <Tag color={(data.freeSeats - data?.participants.length) > 0 ? 'green' : 'red'}>
                                {(data?.freeSeats - data?.participants.length)}
                            </Tag>
                        </Descriptions.Item>
                    </Descriptions>
                    {data?.requestType == RequestType.ByDriver && <Descriptions
                        column={1}
                    >
                        <Descriptions.Item
                            className={styles.requestCardDescription}
                            label={<><Tooltip title="Цена за поездку"><DollarOutlined/></Tooltip> Цена за поездку</>}
                        >
                            {data.driverPrice ? `${data.driverPrice}₽ (суммарно со всех участников)` : "На ваше усмотрение"}
                        </Descriptions.Item>
                    </Descriptions>}
                    {data?.requestType == RequestType.ByDriver && <Descriptions
                        column={1}
                    >
                        <Descriptions.Item
                            className={styles.requestCardDescription}
                            label={<><Tooltip title="Модель авто">< CarOutlined /></Tooltip> Модель авто</>}
                        >
                            {data.driver?.carBrand} {data.driver?.carModel}
                        </Descriptions.Item>
                    </Descriptions>}
                    {data?.imagePath && <><Descriptions
                        column={1}
                    >
                        <Descriptions.Item
                            className={styles.requestCardDescription}
                            label={<><Tooltip title="Фото места старта"><PictureOutlined/></Tooltip>Фото места старта</>}
                        >
                            <></>
                        </Descriptions.Item>
                    </Descriptions>
                        <Image
                            className={styles.startPhoto}
                            alt="basic"
                            src={data.imagePath}
                        /></>}

                    <Divider className={styles.requestCardDivider}/>

                    {data?.driver && <>
                        <div>
                            <h4 style={{marginBottom: 8, display: 'flex', alignItems: 'center', gap: 8}}>
                                <img style={{width: 14, height: 14}} src={SteeringIcon}/> Водитель
                            </h4>
                            <ParticipantTag
                                participant={data.driver}
                                tooltips={driverTooltips}
                                requestId={data.id}
                                showRateElement={!data.isActive && user?.id != data.driver.id}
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
                                        participant={p}
                                        tooltips={[
                                            leaderTooltip
                                        ]}
                                        key={i}
                                        requestId={data.id}
                                        showRateElement={!data.isActive && user?.id != p.id}
                                    /> :
                                    <ParticipantTag
                                        participant={p}
                                        isRemovingThis={isRemovingThis}
                                        showKickButton={showKickClick}
                                        onKickClick={() => {
                                            if (isRemovingThis || kickMutation.isPending) return;
                                            kickMutation.mutate(p.id);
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
                    {data.isActive ? <div className={styles.requestCardButtons}>
                        <Button
                            loading={leaveMutation.isPending}
                            onClick={onLeaveClick}
                            type="primary"
                            htmlType="submit"
                            color="red"
                            variant="solid">
                            Отменить участие
                        </Button>
                    </div> : <p className={styles.buttonText}>Данная заявка заверешена. Вы не можете ей управлять</p>}
                </Card>
            </div>
        </>
    );
}