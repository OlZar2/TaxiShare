import {Col, Form, Row, Select, Spin} from "antd";
import type {CarOptionType} from "@/pages/profile/models/types.ts";
import React from "react";

interface CarModelSelectProps{
    carOptions: CarOptionType[],
    setCarSearch:  React.Dispatch<React.SetStateAction<string>>
    isFetching: boolean;
}

export function CarModelSelect({carOptions, setCarSearch, isFetching}: CarModelSelectProps){
    return (
        <Row gutter={16}>
            <Col span={24}>
                <Form.Item
                    label="Модель автомобиля"
                    name="carModelId"
                >
                    <Select
                        allowClear
                        showSearch
                        placeholder="Начните вводить марку или модель"
                        filterOption={false}
                        onSearch={setCarSearch}
                        options={carOptions}
                        notFoundContent={isFetching ? <Spin size="small" /> : "Ничего не найдено"}
                        size="large"
                    />
                </Form.Item>
            </Col>
        </Row>
    )
}