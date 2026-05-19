import {InputNumber, Modal} from "antd";

type Props = {
    open: boolean;
    value: number | null;
    onChange: (value: number | null) => void;
    onCancel: () => void;
    onSubmit: () => void;
};

export function DriverResponseModal({
                                        open,
                                        value,
                                        onChange,
                                        onCancel,
                                        onSubmit,
                                    }: Props) {
    return (
        <Modal
            open={open}
            onCancel={onCancel}
            onOk={onSubmit}
            title="Отклик как водитель"
            okText="Отправить отклик"
            cancelText="Отмена"
        >
            <p style={{ marginBottom: 12 }}>
                Укажите цену, за которую вы готовы выполнить заказ.
            </p>

            <InputNumber
                style={{ width: "100%" }}
                min={1}
                step={50}
                placeholder="Введите цену"
                value={value ?? undefined}
                onChange={(newValue) =>
                    onChange(typeof newValue === "number" ? newValue : null)
                }
                addonAfter="₽"
            />
        </Modal>
    );
}