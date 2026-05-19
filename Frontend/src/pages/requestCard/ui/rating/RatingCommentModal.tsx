import {Input, Modal} from "antd";

interface RatingCommentModalProps{
    open: boolean;
    value?: string;
    onChange: (value: string) => void;
    onCancel: () => void;
    onSubmit: () => void;
    loading: boolean;
}

export function RatingCommentModal({open, onCancel, onSubmit, value, onChange, loading}: RatingCommentModalProps){
    return <Modal
        open={open}
        onCancel={onCancel}
        onOk={onSubmit}
        title="Причина низкой оценки"
        okText="Отправить оценку"
        cancelText="Отмена"
        confirmLoading={loading}
    >
        <p style={{ marginBottom: 12 }}>
            Укажите причину низкой оценки.
        </p>

        <Input
            style={{ width: "100%" }}
            value={value}
            onChange={(e) => onChange(e.target.value)}
            placeholder="Укажите причину"
        />
    </Modal>
}