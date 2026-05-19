import styles from "@/pages/allRequests/ui/AllRequests.module.scss";

interface RequestsLegendProps {
    showLasts?: boolean;
}

export function RequestsLegend({showLasts}: RequestsLegendProps) {
    return <div className={styles.requestsLegend}>
        {showLasts && <div className={styles.legendItem}>
            <span className={`${styles.legendColor} ${styles.oldColor}`}></span>
            <span>Прошлая заявка</span>
        </div>}
        <div className={styles.legendItem}>
            <span className={`${styles.legendColor} ${styles.activeColor}`}></span>
            <span>Я участник</span>
        </div>
        <div className={styles.legendItem}>
            <span className={`${styles.legendColor} ${styles.candidateColor}`}></span>
            <span>Я кандидат</span>
        </div>
        <div className={styles.legendItem}>
            <span className={`${styles.legendColor} ${styles.driverColor}`}></span>
            <span>Я водитель</span>
        </div>
    </div>
}