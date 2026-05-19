import type {RequestParticipant} from "@/pages/requestCard/models/types";
import {Avatar, Button, Popconfirm, Rate, Tag, Tooltip} from "antd";
import vkImg from "@/shared/assets/vk.png";
import tgImg from "@/shared/assets/telegram.png";
import styles from './RequestCard.module.scss';
import {useState} from "react";
import {useNotification} from "@/shared/notifications";
import {fetchRateParticipant} from "@/shared/api/requests.ts";
import {RatingCommentModal} from "@/pages/requestCard/ui/rating/RatingCommentModal.tsx";
import {QuestionCircleOutlined} from "@ant-design/icons";
import useBreakpoint from "antd/es/grid/hooks/useBreakpoint";

interface TooltipInfo {
    tooltipIcon: string;
    tooltipText: string;
    tooltipClassname: string
}

interface ParticipantTagProps{
    participant: RequestParticipant;
    isRemovingThis?: boolean;
    showKickButton?: boolean;
    onKickClick?: () => void;
    key?: number;
    tooltips?: TooltipInfo[];
    onClick?: () => void;
    showRateElement?: boolean;
    requestId: string;
    showRemoveConfirmation?: boolean;
}

export function ParticipantTag({
   participant,
   showKickButton,
   isRemovingThis,
   onKickClick,
   key,
   onClick,
   tooltips,
   showRateElement,
   requestId,
   showRemoveConfirmation}: ParticipantTagProps){
    const screens = useBreakpoint();
    const { showError } = useNotification();
    const [rating, setRating] = useState(participant.rateByCurrentUser);
    const [ratingCommentPopupOpen, setRatingCommentPopupOpen] = useState(false);
    const [newRatingBeforeCommentCheck, setNewRatingBeforeCommentCheck] = useState<number>();
    const [comment, setComment] = useState<string>();
    const [popupLoading, setPopupLoading] = useState(false);

    async function onRateClick(rating: number) {
        if(rating <= 3){
            setNewRatingBeforeCommentCheck(rating);
            setRatingCommentPopupOpen(true);
            return;
        }

        setRating(rating);
        try{
            await fetchRateParticipant(requestId, participant.id, rating, comment);
        }
        catch{
            showError("Ошибка", "Ошибка оценки пользователя. Попробуйте еще раз");
        }
    }

    function onModalCancel(){
        setRatingCommentPopupOpen(false)
        setNewRatingBeforeCommentCheck(undefined)
    }

    async function onRatePopupSubmit() {
        setPopupLoading(true);
        try{
            fetchRateParticipant(requestId, participant.id, newRatingBeforeCommentCheck!, comment);
        }
        catch{
            showError("Ошибка", "Ошибка оценки пользователя. Попробуйте еще раз");
        }
        finally {
            setPopupLoading(false);
            setRatingCommentPopupOpen(false);
        }
        setRating(newRatingBeforeCommentCheck);
    }

    const participantDisplayName = screens.sm
        ? `${participant.name} ${participant.surname}`
        : `${participant.surname} ${participant.name?.[0] ?? ""}.`;

    return (<><div className={styles.participantContainer} key={key}>
        <Tag
            className={styles.requestParticipantTag}
            color="default"
            onClick={onClick}
            icon={
                <div style={{ display: 'flex', alignItems: 'center' }}>
                    {tooltips?.map(t => <Tooltip
                        trigger={['hover', 'click']}
                        className={t.tooltipClassname}
                        title={t.tooltipText}>
                            <div>
                                <img src={t.tooltipIcon}/>
                            </div>
                        </Tooltip>)
                    }
                </div>
            }
        >
            <Avatar src={participant.avatarUrl} className={styles.avatar}/>
            {participantDisplayName}

            <div style={{ marginLeft: 4 }}>
                    ⭐{participant.rating != null ? Math.round(participant.rating * 100) / 100 : 5}
            </div>

        </Tag>
        {participant.vkLink && <a
            className={styles.participantLinkContainer}
            href={`https://vk.com/id${participant.vkLink}`}
        >
            <img src={vkImg} alt={"ВК"}/>
        </a>
        }
        {participant.tgLink && <a
            className={styles.participantLinkContainer}
            href={`https://t.me/${participant.tgLink}`}
        >
            <img src={tgImg} alt={"ТГ"}/>
        </a>
        }
        {showRateElement && screens.md &&
            <>
                Оценить:
                <Rate value={rating} onChange={(value) => onRateClick(value)}/>
            </>
        }
        {showRemoveConfirmation && showKickButton &&
            <Popconfirm
                title="Исключить водителя"
                description="Вы действительно хотите исключить водителя?"
                icon={<QuestionCircleOutlined style={{ color: 'red' }} />}
                onConfirm={onKickClick}
                okText={"Исключить"}
                cancelText={"Отмена"}
            >
                <Button
                    loading={isRemovingThis}
                    type="primary"
                    htmlType="submit"
                    color="red"
                    variant="solid"
                    size="small"
                >
                    Исключить
                </Button>
            </Popconfirm>}
        {showKickButton && !showRemoveConfirmation && <Button
            loading={isRemovingThis}
            onClick={onKickClick}
            type="primary"
            htmlType="submit"
            color="red"
            variant="solid"
            size="small"
        >
            Исключить
        </Button>
        }
        <RatingCommentModal
            open={ratingCommentPopupOpen}
            onChange={(value: string) => setComment(value)}
            value={comment}
            onCancel={onModalCancel}
            onSubmit={onRatePopupSubmit}
            loading={popupLoading}
        />
    </div>
    {showRateElement && !screens.md &&
        <div style={{ marginTop: 5, display: "flex", alignItems: 'center', justifyContent: 'flex-start', gap: 5 }}>
            Оценить:
            <Rate value={rating} onChange={(value) => onRateClick(value)}/>
        </div>
    }
    </>)
}