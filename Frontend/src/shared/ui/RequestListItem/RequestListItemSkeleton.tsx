import styles from './RequestListItem.module.scss';

export function RequestListItemSkeleton(){
    return <div className={styles.rowContainer}>
            <div className={styles.skeletonBlock}></div>
        </div>
}