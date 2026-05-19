import styles from "@/pages/requestCard/ui/RequestCard.module.scss";
import {Divider} from "antd";

export function RequestByDriverWarning(){
    return <>
        <p className={styles.requestWarning}>
            Заявка от водителя. Поездку выполнит пользователь приложения на личном автомобиле, а не такси-сервис.
        </p>
        <Divider className={styles.requestCardDivider}/>
    </>
}