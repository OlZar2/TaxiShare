import styles from './Header.module.scss';
import LogoImage from '@/shared/assets/logo.jpg'

export default function Logo(){
    return <div className={styles.logoImageContainer}>
        <img src={LogoImage}></img>
    </div>
}