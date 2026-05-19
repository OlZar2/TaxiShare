import styles from "../RequestCard.module.scss"
import { Card, Segmented } from "antd";
import {useNavigate, useParams} from "react-router-dom";
import {useMutation, useQuery, useQueryClient} from "@tanstack/react-query";
import {
    fetchChoseParticipant, fetchDeleteCandidate,
    fetchDeleteParticipant,
    fetchRequestCardWithParticipants
} from "@/pages/requestCard/api/client.ts";
import { useState } from "react";
import {DriverResponsesSection} from "@/pages/requestCard/ui/guest/DriverResponsesSection.tsx";
import {useAuth} from "@/shared/auth";
import {useNotification} from "@/shared/notifications";
import {
    ParticipantPassengerRequestSection
} from "@/pages/requestCard/ui/participant/ParticipantPassengerRequestSection.tsx";
import type {RequestCardForRender, RequestCardWithParticipants} from "@/pages/requestCard/models/types";
import dayjs from "dayjs";
import {ParticipantRequestCommonInfo} from "@/pages/requestCard/ui/participant/ParticipantRequestCommonInfo.tsx";

type ViewMode = "passenger" | "driver";

export function RequestCardAsParticipantNew() {
    const { requestId } = useParams();
    const queryClient = useQueryClient();
    const navigate = useNavigate();

    const {user} = useAuth();
    const { showSuccess, showError } = useNotification();
    const [removingParticipantId, setRemovingParticipantId] = useState<string | null>(null);
    const [choosingPaticipantId, setChoosingCandidateId] = useState<string | null>(null);

    const [viewMode, setViewMode] = useState<ViewMode>("passenger");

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

    const deleteCandidateMutation = useMutation({
        mutationFn: (userId: string) => fetchDeleteCandidate(requestId!, userId),
        onError: () => showError("Ошибка", "Не удалось исключить/выйти из заявки. Попробуйте позже"),
        onSuccess: async () => {
            navigate("/");
            showSuccess("Успех", "Вы вышли из заявки");

            await queryClient.invalidateQueries({
                queryKey: ["isInCandidates", requestId],
            });

            await queryClient.invalidateQueries({
                queryKey: ["requestCard", requestId],
            });

            await queryClient.invalidateQueries({
                queryKey: ["requestCardWithParticipants", requestId],
            });
        },
    })

    function onLeaveClick(){
        leaveMutation.mutate();
    }

    async function onLeaveSuccess() {
        showSuccess("Успех", "Вы вышли из заявки");

        await queryClient.cancelQueries({ queryKey: ['requestCardWithParticipants', requestId] });
        await queryClient.cancelQueries({ queryKey: ['requestCard', requestId] });
        await queryClient.cancelQueries({ queryKey: ['isInRequest', requestId] });

        queryClient.removeQueries({ queryKey: ['requestCardWithParticipants', requestId] });
        queryClient.removeQueries({ queryKey: ['requestCard', requestId] });
        queryClient.removeQueries({ queryKey: ['isInRequest', requestId] });

        navigate("/");
    }

    async function onChooseParticipantSuccess() {
        showSuccess("Успех", "Исполнитель выбран");
        await queryClient.invalidateQueries({ queryKey: ['isInRequest', requestId] });

        await queryClient.invalidateQueries({
            queryKey: ['requestCard', requestId],
        });

        await queryClient.cancelQueries({ queryKey: ['requestCardWithParticipants', requestId] });
        queryClient.removeQueries({ queryKey: ['requestCardWithParticipants', requestId] });

        await queryClient.cancelQueries({ queryKey: ['isInRequest', requestId] });
        queryClient.removeQueries({ queryKey: ['isInRequest', requestId] });

        navigate(`/request/${requestId}`);
    }

    const leaveMutation = useMutation({
        mutationFn: () => fetchDeleteParticipant(requestId!, user!.id),
        onError: () => showError("Ошибка", "Не удалось исключить/выйти из заявки. Попробуйте позже"),
        onSuccess: async () => {
            await onLeaveSuccess();
        },
    });

    const choseParticipantMutation = useMutation({
        mutationFn: (candidateId: string) => fetchChoseParticipant(requestId!, candidateId),
        onMutate: (candidateId) => {
            setChoosingCandidateId(candidateId);
        },

        onSettled: () => {
            setChoosingCandidateId(null);
        },

        onError: () => showError("Ошибка", "Не удалось выбрать исполнителя. Попробуйте позже"),
        onSuccess: async () => {
            await onChooseParticipantSuccess();
        },
    });

    function onKickClick(userId: string) {
        if (kickMutation.isPending) return;
        kickMutation.mutate(userId)
    }

    function onChoseCandidateClick(userId: string){
        if (choseParticipantMutation.isPending) return;
        choseParticipantMutation.mutate(userId)
    }

    if (isPending) {
        return <div className={styles.skeletonCard}></div>;
    }

    if (isError) {
        return <span>Error: {error.message}</span>;
    }

    const showSwitcher = data?.isDriverSearchFeatureEnabled && data.leader.id == user?.id && !data.driver && data.isActive

    return (
        <>
            <div className={styles.cardContainer}>
                {showSwitcher && <div className={styles.modeSwitcherContainer}>
                    {<Segmented<ViewMode>
                        className={styles.viewModeSegmented}
                        block
                        value={viewMode}
                        onChange={(value) => setViewMode(value)}
                        options={[
                            {label: "Пассажир", value: "passenger"},
                            {label: "Водитель", value: "driver"},
                        ]}
                    />}
                </div>}
                <Card
                    title={<span>Заявка №{requestId}</span>}
                    className={styles.requestFormCard}
                >
                    <ParticipantRequestCommonInfo data={data}/>

                    {viewMode === "passenger" && (
                        <ParticipantPassengerRequestSection
                            data={data}
                            removingParticipantId={removingParticipantId}
                            onUserClick={()=>{}}
                            onKickClick={onKickClick}
                            isLeaving={leaveMutation.isPending}
                            onLeaveClick={onLeaveClick}
                            onDriverLeaveClick={deleteCandidateMutation.mutate}
                        />
                    )}

                    {viewMode === "driver" && (
                        <DriverResponsesSection
                            driverResponses={data?.driverCandidates}
                            isForLeader={true}
                            showResponseButton={false}
                            onChoseClick={onChoseCandidateClick}
                            choosingParticipantId={choosingPaticipantId}
                        />
                    )}
                </Card>
            </div>
        </>
    );
}