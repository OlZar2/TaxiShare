import cn from "classnames";
import styles from "./CarSeatPicker.module.scss";
import { Avatar, Button, Rate, Tag, Tooltip } from "antd";
import LeaderIcon from "@/shared/assets/award.png";
import { UserOutlined } from "@ant-design/icons";
import vkImg from "@/shared/assets/vk.png";
import tgImg from "@/shared/assets/telegram.png";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { fetchDeleteParticipant } from "@/pages/requestCard/api/client.ts";
import { useNotification } from "@/shared/notifications";
import type { RequestParticipant } from "@/pages/requestCard/models/types";
import { useState } from "react";
import { fetchRateParticipant } from "@/shared/api/requests.ts";

type Props = {
    value?: number[];
    onChange?: (v: number[]) => void;
    occupiedSeats?: number[];
    maxSelected: number;
    className?: string;
    isActive?: boolean;
    leader?: RequestParticipant;
    participants?: RequestParticipant[];
    occupiedSeatsByLeader?: number[];
    showKickButton?: boolean;
    requestId?: string;
    showRateElement?: boolean;
    currentUserId?: string;
};

export function CarSeatPicker({
                                  value = [],
                                  onChange,
                                  occupiedSeats = [],
                                  maxSelected,
                                  className,
                                  isActive = true,
                                  leader,
                                  participants,
                                  occupiedSeatsByLeader,
                                  showKickButton,
                                  requestId,
                                  showRateElement,
                                  currentUserId,
                              }: Props) {
    const selected = value;

    const isDisabled = (id: number) => occupiedSeats.includes(id);
    const isSelected = (id: number) => selected.includes(id);
    const atLimit = selected.length >= maxSelected;

    const handleToggle = (id: number) => {
        if (!isActive) return;
        if (isDisabled(id)) return;

        if (isSelected(id)) {
            onChange?.(selected.filter((x) => x !== id));
            return;
        }

        if (atLimit) return;

        onChange?.([...selected, id]);
    };

    const zeroPlaceParticipant = participants?.find((p) => p.carSeat === 0);
    const firstPlaceParticipant = participants?.find((p) => p.carSeat === 1);
    const secondPlaceParticipant = participants?.find((p) => p.carSeat === 2);
    const thirdPlaceParticipant = participants?.find((p) => p.carSeat === 3);

    return (
        <div className={cn(styles.seatPicker, className)}>
            {isActive && (
                <div className={styles.seatTopHint}>
                    Нужно выбрать: <b>{maxSelected}</b>
                    {maxSelected === 1 ? " место" : maxSelected < 5 ? " места" : " мест"}.
                    Выбрано: <b>{selected.length}</b>
                </div>
            )}

            <div className={styles.firstLineSeatRow}>
                <div className={cn(styles.seat, styles.seatGhost)} aria-hidden />

                <Seat
                    seatId={0}
                    label="1A"
                    hint="Переднее пассажирское"
                    selected={isActive && isSelected(0)}
                    disabled={isActive && (isDisabled(0) || (!isSelected(0) && atLimit))}
                    active={isActive}
                    onToggle={handleToggle}
                    participant={zeroPlaceParticipant}
                    leader={leader}
                    isForLeader={occupiedSeatsByLeader?.includes(0)}
                    showKickButton={showKickButton}
                    requestId={requestId}
                    showRateElement={
                        !!zeroPlaceParticipant &&
                        !!showRateElement &&
                        zeroPlaceParticipant.id !== currentUserId
                    }
                />

                <div className={cn(styles.seat, styles.seatGhost)} aria-hidden />
            </div>

            <div className={styles.aisle} aria-hidden />

            <div className={styles.seatRow}>
                <Seat
                    seatId={1}
                    label="2A"
                    hint="Заднее левое"
                    selected={isActive && isSelected(1)}
                    disabled={isActive && (isDisabled(1) || (!isSelected(1) && atLimit))}
                    active={isActive}
                    onToggle={handleToggle}
                    participant={firstPlaceParticipant}
                    isForLeader={occupiedSeatsByLeader?.includes(1)}
                    leader={leader}
                    showKickButton={showKickButton}
                    requestId={requestId}
                    showRateElement={
                        !!firstPlaceParticipant &&
                        !!showRateElement &&
                        firstPlaceParticipant.id !== currentUserId
                    }
                />

                <Seat
                    seatId={2}
                    label="2B"
                    hint="Заднее среднее"
                    selected={isActive && isSelected(2)}
                    disabled={isActive && (isDisabled(2) || (!isSelected(2) && atLimit))}
                    active={isActive}
                    onToggle={handleToggle}
                    participant={secondPlaceParticipant}
                    isForLeader={occupiedSeatsByLeader?.includes(2)}
                    leader={leader}
                    showKickButton={showKickButton}
                    requestId={requestId}
                    showRateElement={
                        !!secondPlaceParticipant &&
                        !!showRateElement &&
                        secondPlaceParticipant.id !== currentUserId
                    }
                />

                <Seat
                    seatId={3}
                    label="2C"
                    hint="Заднее правое"
                    selected={isActive && isSelected(3)}
                    disabled={isActive && (isDisabled(3) || (!isSelected(3) && atLimit))}
                    active={isActive}
                    onToggle={handleToggle}
                    participant={thirdPlaceParticipant}
                    isForLeader={occupiedSeatsByLeader?.includes(3)}
                    leader={leader}
                    showKickButton={showKickButton}
                    requestId={requestId}
                    showRateElement={
                        !!thirdPlaceParticipant &&
                        !!showRateElement &&
                        thirdPlaceParticipant.id !== currentUserId
                    }
                />
            </div>

            {isActive && (
                <div className={styles.seatLegend}>
                    <span>
                        <span className={cn(styles.legendDot, styles.legendFree)} />
                        свободно
                    </span>
                    <span>
                        <span className={cn(styles.legendDot, styles.legendSelected)} />
                        занято вами
                    </span>
                    <span>
                        <span className={cn(styles.legendDot, styles.legendBusy)} />
                        недоступно
                    </span>
                </div>
            )}
        </div>
    );
}

type SeatProps = {
    seatId: number;
    label: string;
    hint: string;
    selected: boolean;
    disabled: boolean;
    active?: boolean;
    isForLeader?: boolean;
    onToggle: (v: number) => void;
    participant?: RequestParticipant;
    leader?: RequestParticipant;
    requestId?: string;
    showKickButton?: boolean;
    showRateElement?: boolean;
};

function Seat({
                  seatId,
                  label,
                  hint,
                  selected,
                  disabled,
                  active = true,
                  onToggle,
                  participant,
                  isForLeader,
                  leader,
                  requestId,
                  showKickButton,
                  showRateElement,
              }: SeatProps) {
    const queryClient = useQueryClient();
    const [rating, setRating] = useState(participant?.rateByCurrentUser ?? 0);
    const { showSuccess, showError } = useNotification();

    const kickMutation = useMutation({
        mutationFn: (participantId: string) => fetchDeleteParticipant(requestId!, participantId),

        onError: () => {
            showError("Ошибка", "Не удалось исключить пользователя. Попробуйте позже");
        },

        onSuccess: async () => {
            showSuccess("Успех", "Пользователь исключён из заявки");

            await queryClient.invalidateQueries({
                queryKey: ["requestCardWithParticipants", requestId],
            });
            await queryClient.invalidateQueries({
                queryKey: ["requestCard", requestId],
            });
            await queryClient.invalidateQueries({
                queryKey: ["isInRequest", requestId],
            });
        },
    });

    async function onRateClick(value: number) {
        if (!requestId || !participant) return;

        const oldRating = rating;

        try {
            setRating(value);
            await fetchRateParticipant(requestId, participant.id, value);
        } catch {
            setRating(oldRating);
            showError("Ошибка", "Ошибка оценки пользователя. Попробуйте еще раз");
        }
    }

    const handleSeatClick = () => {
        if (disabled || !active) return;
        onToggle(seatId);
    };

    const handleSeatKeyDown = (event: React.KeyboardEvent<HTMLDivElement>) => {
        if (disabled || !active) return;

        if (event.key === "Enter" || event.key === " ") {
            event.preventDefault();
            onToggle(seatId);
        }
    };

    return (
        <div
            role="button"
            tabIndex={disabled ? -1 : 0}
            className={cn(styles.seat, {
                [styles.seatSelected]: selected,
                [styles.seatDisabled]: disabled,
                [styles.seatActive]: active && !disabled,
            })}
            onClick={handleSeatClick}
            onKeyDown={handleSeatKeyDown}
            aria-pressed={selected}
            aria-disabled={disabled}
        >
            <div className={styles.seatLabel}>{label}</div>
            <div className={styles.seatHint}>{hint}</div>

            {participant && (
                <>
                    <ParticipantTag participant={participant} />

                    {showRateElement && (
                        <div
                            className={styles.rateWrapper}
                            onClick={(e) => e.stopPropagation()}
                            onMouseDown={(e) => e.stopPropagation()}
                        >
                            <Rate value={rating} onChange={onRateClick} />
                        </div>
                    )}

                    {showKickButton && (
                        <Button
                            loading={kickMutation.isPending}
                            onClick={(e) => {
                                e.stopPropagation();

                                if (kickMutation.isPending) return;
                                kickMutation.mutate(participant.id);
                            }}
                            type="primary"
                            htmlType="button"
                            color="red"
                            variant="solid"
                            size="small"
                            className={styles.kickButton}
                        >
                            Исключить
                        </Button>
                    )}
                </>
            )}

            {isForLeader && leader && <LeaderTag leader={leader} />}
        </div>
    );
}

function ParticipantTag({ participant }: { participant: RequestParticipant }) {
    return (
        <Tag className={styles.requestParticipantTag} color="blue">
            <Avatar
                src={participant.avatarUrl}
                className={styles.avatar}
                icon={<UserOutlined />}
            />

            <div className={styles.participantName}>
                {participant.name} {participant.surname}
            </div>

            <div className={styles.participantRating}>
                ⭐{participant.rating != null ? Math.round(participant.rating * 100) / 100 : 5}
            </div>

            <ParticipantLinks participant={participant} />
        </Tag>
    );
}

function LeaderTag({ leader }: { leader: RequestParticipant }) {
    return (
        <Tag className={styles.requestParticipantTag} color="blue">
            <Tooltip
                trigger={["hover", "click"]}
                className={styles.leaderTooltip}
                title="Создатель заказа. Свяжитесь с ним для уточнения деталей."
            >
                <div
                    className={styles.leaderIconWrapper}
                    onClick={(e) => {
                        e.preventDefault();
                        e.stopPropagation();
                    }}
                >
                    <img src={LeaderIcon} alt="Создатель заказа" />
                </div>
            </Tooltip>

            <Avatar
                src={leader.avatarUrl}
                className={styles.avatar}
                icon={<UserOutlined />}
            />

            <div className={styles.participantName}>
                {leader.name} {leader.surname}
            </div>

            <div className={styles.participantRating}>
                ⭐{leader.rating != null ? Math.round(leader.rating * 100) / 100 : 5}
            </div>

            <ParticipantLinks participant={leader} />
        </Tag>
    );
}

function ParticipantLinks({ participant }: { participant: RequestParticipant }) {
    return (
        <div className={styles.participantLinks}>
            {participant.vkLink && (
                <a
                    className={styles.participantLinkContainer}
                    href={`https://vk.com/id${participant.vkLink}`}
                    target="_blank"
                    rel="noreferrer"
                    onClick={(e) => e.stopPropagation()}
                >
                    <img src={vkImg} alt="ВК" />
                </a>
            )}

            {participant.tgLink && (
                <a
                    className={styles.participantLinkContainer}
                    href={`https://t.me/${participant.tgLink}`}
                    target="_blank"
                    rel="noreferrer"
                    onClick={(e) => e.stopPropagation()}
                >
                    <img src={tgImg} alt="ТГ" />
                </a>
            )}
        </div>
    );
}