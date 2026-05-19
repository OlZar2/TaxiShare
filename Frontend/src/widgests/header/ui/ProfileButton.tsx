import { useNavigate } from 'react-router-dom';
import {Avatar, Button, Dropdown, type MenuProps} from "antd";
import {oidc} from "@/shared/api";
import {useAuth} from "@/shared/auth";
import {UserOutlined} from "@ant-design/icons";
import styles from "./Header.module.scss";

export default function ProfileButton() {
    const { user } = useAuth();
    const navigate = useNavigate();

    async function onLoginClick() {
        await oidc.signinRedirect();
    }

    const items: MenuProps['items'] = [];

    if (user?.role === 'Admin') {
        items.push({
            label: 'Админ-панель',
            key: 'admin',
            onClick: () => navigate('/admin/areas'),
        });
    }

    if(user == null){
        items.push({
            label: 'Войти',
            key: 'auth',
            onClick: onLoginClick,
        });
    }

    items.push({
        label: 'Профиль',
        key: 'profile',
        onClick: () => navigate('/profile'),
    });


    const menuProps = {
        items,
    };

    if (user == null) {
        return (
            <Button
                color="green"
                variant="solid"
                className={styles.createRequestButton}
                onClick={onLoginClick}
            >
                Войти
            </Button>
        );
    }

    if(items.length == 1){
        return (
            <Avatar
                onClick={() => {navigate('/profile')}}
                src={user.avatarUrl}
                className={styles.avatar}
                icon={<UserOutlined />}
            />
        );
    }

    return (
        <Dropdown menu={menuProps} trigger={['click']} placement="bottomRight">
            <Avatar
                src={user.avatarUrl}
                className={styles.avatar}
                icon={<UserOutlined />}
            />
        </Dropdown>
    );
}
