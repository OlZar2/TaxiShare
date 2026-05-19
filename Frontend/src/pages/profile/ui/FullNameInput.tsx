import {Col, Form, Input, Row} from "antd";
import type {UserInfo} from "@/shared/auth/authContext.ts";

interface FullNameInputProps {
    user: UserInfo | null;
}

export function FullNameInput({user}: FullNameInputProps){
    return(
        <Row gutter={16}>
            <Col xs={24} sm={12}>
                <Form.Item
                    label="Имя"
                    name="name"
                    initialValue={user?.name}
                    rules={[
                        { required: true, message: "Введите имя" },
                        { min: 2, message: "Минимум 2 символа" },
                    ]}
                >
                    <Input size="large" placeholder="Введите имя" />
                </Form.Item>
            </Col>

            <Col xs={24} sm={12}>
                <Form.Item
                    label="Фамилия"
                    name="surname"
                    initialValue={user?.surname}
                    rules={[
                        { required: true, message: "Введите фамилию" },
                        { min: 2, message: "Минимум 2 символа" },
                    ]}
                >
                    <Input size="large" placeholder="Введите фамилию" />
                </Form.Item>
            </Col>
        </Row>
    )
}