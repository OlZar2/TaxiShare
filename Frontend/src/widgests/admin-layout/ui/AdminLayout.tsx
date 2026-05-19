import MapIcon from '@/shared/assets/map.png'
import {UserOutlined} from "@ant-design/icons";
import { Menu } from 'antd'
import type { MenuProps } from 'antd'
import styles from './AdminLayout.module.scss'
import {Outlet, useNavigate} from "react-router-dom";
import {useMemo} from "react";

type MenuItem = Required<MenuProps>['items'][number];

export function AdminLayout(){
    const navigate = useNavigate();

    const items: MenuItem[] = useMemo(() => ([
        {
            key: '/admin/areas',
            icon: <img src={MapIcon} alt="" style={{ width: 16, height: 16 }} />,
            label: 'Редактор областей',
            onClick: () => navigate('/admin/areas'),
        },
        {
            key: '/admin/users',
            icon: <UserOutlined />,
            label: 'Управление пользователями',
            onClick: () => navigate('/admin/users'),
        },
    ]), [navigate]);

    const selectedKey =
        location.pathname.startsWith('/admin/users') ? '/admin/users'
            : location.pathname.startsWith('/admin/areas') ? '/admin/areas'
                : '/admin/areas';

    return (
        <>
            <Menu
                className={styles.menu}
                selectedKeys={[selectedKey]}
                mode="horizontal"
                items={items}
            />
            <Outlet/>
        </>
    );
}