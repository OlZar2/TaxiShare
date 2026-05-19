import {useMutation, useQuery, useQueryClient} from "@tanstack/react-query";
import {blockUser, fetchUsers, unblockUser} from "@/pages/userMangement/api/client.ts";
import {useEffect, useMemo, useState} from "react";
import {Button, Input, Modal, Space, Table, Tag} from "antd";
import type {UserAdminListItem} from "@/pages/userMangement/models/types.ts";
import {useNotification} from "@/shared/notifications";

function useDebouncedValue<T>(value: T, delayMs: number) {
    const [debounced, setDebounced] = useState(value);

    useEffect(() => {
        const t = setTimeout(() => setDebounced(value), delayMs);
        return () => clearTimeout(t);
    }, [value, delayMs]);

    return debounced;
}

export function UserManagement() {
    const [page, setPage] = useState(1);
    const [search, setSearch] = useState("");
    const [blockModalOpen, setBlockModalOpen] = useState(false);
    const [selectedUser, setSelectedUser] = useState<UserAdminListItem | null>(null);
    const [reason, setReason] = useState("");
    const debouncedSearch = useDebouncedValue(search, 1000);
    const queryClient = useQueryClient();
    const [actionLoadingUserId, setActionLoadingUserId] = useState<string | null>(null);
    const { showSuccess, showError } = useNotification();

    const openBlockReasonModal = (row: UserAdminListItem) => {
        setSelectedUser(row);
        setReason("");
        setBlockModalOpen(true);
    };

    const closeBlockModal = () => {
        setBlockModalOpen(false);
        setSelectedUser(null);
        setReason("");
    };

    const confirmBlock = async () => {
        const r = reason.trim();
        if (!r) {
            showError("Укажите причину блокировки");
            return;
        }
        if (!selectedUser) return;

        setActionLoadingUserId(selectedUser.id);

        try {
            await blockMutation.mutateAsync({ id: selectedUser.id, message: r });
            closeBlockModal();
        } finally {
            setActionLoadingUserId(null);
        }
    };

    const { isPending, isError, data, error } = useQuery({
        queryKey: ["users", page, debouncedSearch],
        queryFn: () => fetchUsers(page, debouncedSearch),
        staleTime: 0,
    });

    const blockMutation = useMutation({
        mutationFn: ({ id, message }: { id: string; message: string }) =>
            blockUser(id, message),
        onSuccess: async () => {
            showSuccess("Пользователь заблокирован");
            await queryClient.invalidateQueries({ queryKey: ["users"] });
        },
        onError: () => {
            showError("Ошибка при блокировке");
        },
    });

    const unblockMutation = useMutation({
        mutationFn: ({ id }: { id: string }) => unblockUser(id),
        onSuccess: async () => {
            showSuccess("Пользователь разблокирован");
            await queryClient.invalidateQueries({ queryKey: ["users"] });
        },
        onError: () => showError("Ошибка при разблокировке"),
        onSettled: () => setActionLoadingUserId(null),
    });

    const columns = useMemo(
        () => [
            {
                title: "Пользователь",
                key: "user",
                render: (row: UserAdminListItem) => (
                    <div>
                        <div style={{ fontWeight: 600 }}>
                            {row.name} {row.surname ?? ""}
                        </div>
                        <div style={{ opacity: 0.65, fontSize: 12 }}>{row.id}</div>
                    </div>
                ),
            },
            {
                title: "Статус",
                dataIndex: "isBlocked",
                key: "isBlocked",
                width: 160,
                render: (isBlocked: boolean) =>
                    isBlocked ? <Tag color="red">Заблокирован</Tag> : <Tag color="green">Активен</Tag>,
            },
            {
                title: "Действие",
                key: "action",
                width: 180,
                render: (row: UserAdminListItem) => (
                    <Button
                        danger={!row.isBlocked}
                        type={row.isBlocked ? "default" : "primary"}
                        loading={
                            actionLoadingUserId === row.id &&
                            (blockMutation.isPending || unblockMutation.isPending)
                        }
                        onClick={() => {
                            setActionLoadingUserId(row.id);

                            if (row.isBlocked) {
                                unblockMutation.mutate({ id: row.id });
                            } else {
                                openBlockReasonModal(row);
                            }
                        }}
                    >
                        {row.isBlocked ? "Разблокировать" : "Заблокировать"}
                    </Button>
                )
            },
        ],
        [blockMutation.isPending, openBlockReasonModal, unblockMutation]
    );

    return (
        <>
            <Space direction="vertical" style={{ width: "100%", marginTop: "10px" }} size={12}>
                <Input.Search
                    value={search}
                    onChange={(e) => {
                        setPage(1);
                        setSearch(e.target.value);
                    }}
                    allowClear
                    placeholder="Поиск по имени…"
                    style={{ maxWidth: 420 }}
                />

                <Table
                    rowKey={(r) => r.id}
                    columns={columns}
                    dataSource={data?.items ?? []}
                    loading={isPending}
                    pagination={false}
                />

                <Space style={{ marginTop: 12, display: "flex", justifyContent: "right" }}>
                    <Button disabled={page === 1} onClick={() => setPage((p) => Math.max(1, p - 1))}>
                        Назад
                    </Button>
                    <Button disabled={!data?.hasNext} onClick={() => setPage((p) => p + 1)}>
                        Вперёд
                    </Button>
                </Space>

                {isError && <div style={{ color: "crimson" }}>Error: {error.message}</div>}
            </Space>
            <Modal
                title={
                    selectedUser
                        ? `Причина блокировки: ${selectedUser.name} ${selectedUser.surname ?? ""}`
                        : "Причина блокировки"
                }
                open={blockModalOpen}
                onCancel={closeBlockModal}
                onOk={confirmBlock}
                okText="Заблокировать"
                okButtonProps={{ danger: true, loading: blockMutation.isPending }}
                cancelText="Отмена"
            >
                <Input.TextArea
                    value={reason}
                    onChange={(e) => setReason(e.target.value)}
                    autoSize={{ minRows: 3, maxRows: 6 }}
                    placeholder="Опишите причину блокировки…"
                />
            </Modal>
        </>
    );
}