import styles from "../RequestCard.module.scss"
import { Card, Segmented } from "antd";
import { useParams } from "react-router-dom";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import {
    fetchDeleteCandidate,
    fetchIsInCandidatesAsync,
    fetchJoinRequest,
    fetchJoinRequestAsCandidate,
    fetchRequestCard
} from "@/pages/requestCard/api/client.ts";
import { useState } from "react";
import type { ApiErrorResponse } from "@/shared/api";
import axios, { type AxiosError } from "axios";
import {RequestCommonInfo} from "@/pages/requestCard/ui/guest/RequestCommonInfo.tsx";
import {PassengerRequestSection} from "@/pages/requestCard/ui/guest/PassengerRequestSection.tsx";
import {DriverResponsesSection} from "@/pages/requestCard/ui/guest/DriverResponsesSection.tsx";
import {DriverResponseModal} from "@/pages/requestCard/ui/guest/DriverResponseModal.tsx";
import {useNotification} from "@/shared/notifications";

type ViewMode = "passenger" | "driver";

export function RequestCardAsGuest() {
    const { requestId } = useParams();
    const queryClient = useQueryClient();

    const [viewMode, setViewMode] = useState<ViewMode>("passenger");

    const [joinErrorHeader, setJoinErrorHeader] = useState<string | null>(null);
    const [joinError, setJoinError] = useState<string | null>(null);
    const [pickedSeats, setPickedSeats] = useState<number[]>([]);

    const [driverModalOpen, setDriverModalOpen] = useState(false);
    const [driverOfferPrice, setDriverOfferPrice] = useState<number | null>(null);

    const { showSuccess, showError } = useNotification();

    const { isPending, isError, data, error } = useQuery({
        queryKey: ["requestCard", requestId],
        queryFn: ({ queryKey: [, id] }) => fetchRequestCard(id!),
        enabled: !!requestId,
        staleTime: 0,
    });

    const {
        isPending: isCandidateCheckPending,
        isError: isCandidateCheckError,
        data: isInCandidates,
        error: candidateCheckError,
    } = useQuery({
        queryKey: ["isInCandidates", requestId],
        queryFn: async ({ queryKey: [, id] }) => {
            try {
                return await fetchIsInCandidatesAsync(id!);
            } catch (err: any) {
                if (axios.isAxiosError(err) && err.response?.status === 401) {
                    return false;
                }
                throw err;
            }
        },
        enabled: !!requestId,
        staleTime: 0,
    });

    const joinMutation = useMutation({
        mutationFn: () => fetchJoinRequest(requestId!, pickedSeats[0]),
        onError: (error: AxiosError<ApiErrorResponse>) => {
            onJoinError(error);
        },
        onSuccess: async () => {
            setJoinError(null);
            setJoinErrorHeader(null);

            await queryClient.invalidateQueries({
                queryKey: ["isInRequest", requestId],
            });

            await queryClient.invalidateQueries({
                queryKey: ["requestCard", requestId],
            });
        },
    });

    const leaveAsDriverMutation = useMutation({
        mutationFn: (userId: string) => fetchDeleteCandidate(requestId!, userId),
        onError: () => showError("Ошибка", "Не удалось исключить/выйти из заявки. Попробуйте позже"),
        onSuccess: async () => {
            await queryClient.invalidateQueries({
                queryKey: ["isInCandidates", requestId],
            });

            await queryClient.invalidateQueries({
                queryKey: ["requestCard", requestId],
            });

            showSuccess("Вы успешно отменили отклик");
        },
    })


    const joinAsCandidateMutation = useMutation({
        mutationFn: () => fetchJoinRequestAsCandidate(requestId!, driverOfferPrice!),
        onError: (error: AxiosError<ApiErrorResponse>) => {
            onJoinError(error);
        },
        onSuccess: async () => {
            setJoinError(null);
            setJoinErrorHeader(null);

            await queryClient.invalidateQueries({
                queryKey: ["isInCandidates", requestId],
            });

            await queryClient.invalidateQueries({
                queryKey: ["requestCard", requestId],
            });

            showSuccess("Вы успешно откликнулись на заявку");
        },
    });

    function onJoinError(error: AxiosError<ApiErrorResponse>) {
        const code = error.response?.data?.error?.code;

        if (code === "TOO_MANY_REQUESTS") {
            setJoinErrorHeader("Вы участвуете в слишком большом количестве заявок");
            setJoinError("Вы не можете участвовать более чем в 3 заявках");
        }
        else if (code === "DRIVER_ACCOUNT_EMPTY") {
            setJoinErrorHeader("Заполните аккаунт");
            setJoinError("Чтобы создать заявку от лица водителя заполните имя, фамилию и модель авто");
        }
        else if (error.status === 401) {
            setJoinErrorHeader("Вы неавторизованы");
            setJoinError("Войдите в аккаунт и попробуйте еще раз");
        } else {
            setJoinErrorHeader("Ошибка");
            setJoinError("Не удалось присоединиться к заявке. Попробуйте позже.");
        }
    }

    function onJoinClick() {
        const needSeatPick = !!data?.occupiedSeatsByLeader;
        const seatSelected = pickedSeats.length > 0;

        if (needSeatPick && !seatSelected) {
            setJoinErrorHeader("Выберите место");
            setJoinError("Чтобы присоединиться к заявке, нужно выбрать свободное место.");
            return;
        }

        joinMutation.mutate();
    }

    function openDriverResponseModal() {
        setDriverOfferPrice(null);
        setDriverModalOpen(true);
    }

    function onPopupSubmit() {
        joinAsCandidateMutation.mutate()
        setDriverModalOpen(false)
    }

    if (isPending || isCandidateCheckPending) {
        return <div className={styles.skeletonCard}></div>;
    }

    if (isError) {
        return <span>Error: {error.message}</span>;
    }
    if(isCandidateCheckError){
        return <span>Error: {candidateCheckError.message}</span>;
    }

    return (
        <>
            <div className={styles.cardContainer}>
                {data?.isDriverSearchFeatureEnabled && !data.driver && <div className={styles.modeSwitcherContainer}>
                    <Segmented<ViewMode>
                        className={styles.viewModeSegmented}
                        block
                        value={viewMode}
                        onChange={(value) => setViewMode(value)}
                        options={[
                            {label: "Пассажир", value: "passenger"},
                            {label: "Водитель", value: "driver"},
                        ]}
                    />
                </div>}
                <Card
                    title={<span>Заявка №{requestId}</span>}
                    className={styles.requestFormCard}
                >
                    <RequestCommonInfo data={data} onUserClick={() => {}} />

                    {viewMode === "passenger" && (
                        <PassengerRequestSection
                            data={data}
                            pickedSeats={pickedSeats}
                            setPickedSeats={setPickedSeats}
                            joinError={joinError}
                            joinErrorHeader={joinErrorHeader}
                            joinPending={joinMutation.isPending}
                            onJoinClick={onJoinClick}
                        />
                    )}

                    {viewMode === "driver" && (
                        <DriverResponsesSection
                            driverResponses={data?.driverCandidates}
                            onRespondClick={openDriverResponseModal}
                            isForLeader={false}
                            showResponseButton={!isInCandidates}
                            isInCandidate={isInCandidates}
                            choosingParticipantId={null}
                            onCancelRespondClick={(userId: string) => leaveAsDriverMutation.mutate(userId)}
                            joinError={joinError}
                            joinErrorHeader={joinErrorHeader}
                        />
                    )}
                </Card>
            </div>

            <DriverResponseModal
                open={driverModalOpen}
                value={driverOfferPrice}
                onChange={setDriverOfferPrice}
                onCancel={() => setDriverModalOpen(false)}
                onSubmit={onPopupSubmit}
            />
        </>
    );
}