import styles from './RequestListItem.module.scss';

export function RequestsHeader(){
    return <div className={`${styles.rowContainer}`}>
        <div className={`${styles.iconColumn} ${styles.requestContainerHeader}`}/>
        <div className={`${styles.startPlaceColumn} ${styles.requestContainerHeader}`}>Место старта</div>
        <div className={`${styles.endPlaceColumn} ${styles.requestContainerHeader}`}>Место приезда</div>
        <div className={`${styles.startDateColumn} ${styles.requestContainerHeader}`}>
            <span className={styles.startDateColumnFull}>Время старта (по Красноярску)</span>
            <span className={styles.startDateColumnShort}>Время (КРСК)</span>
        </div>
        <div className={`${styles.freeSeatsColumn} ${styles.requestContainerHeader}`}>
            <span className={styles.freeSeatsFull}>Свободных мест</span>
            <span className={styles.freeSeatsShort}>Мест</span>
        </div>
        <div className={styles.joinButtonColumn}></div>
    </div>
}