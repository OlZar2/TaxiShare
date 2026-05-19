import CreateRequestButton from './CreateRequestButton'
import styles from './Header.module.scss'
import Logo from './Logo'
import ProfileButton from './ProfileButton'
import RequestsToggler from './RequestsToggler'
import {Link, Outlet} from 'react-router-dom'
import {useAuth} from "@/shared/auth";
import {NotificationBell} from "@/widgests/header/ui/NotificationBell.tsx";

export function Header(){
    const { loading } = useAuth();

    return <>
        <header className={styles.header}>
            <div className={styles.headerContainer}>
                <div className={styles.logoContainer}>
                    <Logo/>
                </div>
                <Link to={"/request/create"} className={styles.createRequestButtonContainer}>
                    <CreateRequestButton/>
                </Link>
                <div className={styles.requestsTogglerButtonContainer}>
                    <RequestsToggler/>
                </div>
                <div style={{display: 'flex'}}>
                    <div className={styles.profileButtonContainer}>
                        {loading ? <div className={styles.profileShimmer} /> : <ProfileButton/>}
                    </div>
                    <div className={styles.notificationBellContainer}>
                        <NotificationBell />
                    </div>
                </div>
            </div>
        </header>
        <Outlet/>
    </> 
}