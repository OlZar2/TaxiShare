import {Button, Tooltip} from 'antd';
import styles from './RequestListItem.module.scss'
import {InfoCircleOutlined, MinusCircleOutlined, PlusCircleOutlined } from '@ant-design/icons';
import dayjs from 'dayjs';
import utc from 'dayjs/plugin/utc';
import {Link} from "react-router-dom";
import type {ReactNode} from "react";

interface RequestListItemProps{
    id: string;
    startPlaceTitle: string,
    endPlaceTitle: string,
    startDate: string,
    seatsLeft: number,
    isMineActive?: boolean,
    isMineOld?: boolean,
    participantsCount: number,
    icon?: ReactNode,
    iconTitle?: string,
    isMineAsDriver: boolean,
    isMineAsParticipant: boolean,
    isMineAsCandidate: boolean,
}

dayjs.extend(utc);

export function RequestListItem({
                                id,
                                startPlaceTitle,
                                endPlaceTitle,
                                startDate,
                                seatsLeft,
                                isMineActive,
                                isMineOld,
                                icon,
                                iconTitle,
                                isMineAsDriver,
                                isMineAsParticipant,
                                isMineAsCandidate}: RequestListItemProps){
    function getBorderStyle(){
        if(isMineOld){
            return styles.myOldRequestContainer
        }
        else if(isMineAsDriver){
            return styles.myDriverRequestContainer
        }
        else if(isMineAsCandidate){
            return styles.myCandidateRequestContainer
        }
        else if(isMineAsParticipant){
            return styles.myActiveRequestContainer
        }
    }


    return <Link
            to={`/request/${id}`}
            className={`
            ${styles.requestContainer} 
            ${styles.rowContainer} 
            ${getBorderStyle()}`}
        >
        <div className={`${styles.iconColumn} ${styles.requestContainerCell}`}>{icon && <Tooltip
            trigger={['hover', 'click']}
            title={iconTitle}>
            <div
                className={styles.iconContainer}
                onClick={(e) => {
                    e.preventDefault();
                    e.stopPropagation();
                }}>
                {icon}
            </div>
        </Tooltip>}</div>
        <div className={`${styles.startPlaceColumn} ${styles.requestContainerCell}`}>{startPlaceTitle}</div>
        <div className={`${styles.endPlaceColumn} ${styles.requestContainerCell}`}>{endPlaceTitle}</div>
        <div className={`${styles.startDateColumn} ${styles.requestContainerCell}`}>{startDate}</div>
        <div className={`${styles.freeSeatsColumn} ${styles.requestContainerCell}`}>{seatsLeft}</div>
        {!isMineOld ?
        (isMineActive ? <Button className={styles.joinButtonColumn} icon={<MinusCircleOutlined/>}>Выйти из заявки</Button> :
            <Button className={styles.joinButtonColumn} icon={<PlusCircleOutlined />}>Присоединиться</Button>) : <Button className={styles.joinButtonColumn} icon={<InfoCircleOutlined />}>Открыть</Button>
        }

    </Link>
}