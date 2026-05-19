import styles from './Header.module.scss';
import { Button } from 'antd';
import useBreakpoint from "antd/es/grid/hooks/useBreakpoint";

export default function CreateRequestButton() {
    const screens = useBreakpoint();

    const isSmall = !screens.sm;

    return <Button color="green" variant="solid" className={styles.createRequestButton}>
        { isSmall ? "Создать" : "Создать заявку"}
    </Button>
}