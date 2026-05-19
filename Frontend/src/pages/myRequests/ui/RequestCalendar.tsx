import { Empty, Timeline, Tag, Button, Calendar, ConfigProvider } from "antd";
import { LeftOutlined, RightOutlined } from "@ant-design/icons";
import type { Dayjs } from "dayjs";
import dayjs from "dayjs";
import "dayjs/locale/ru";
import { Link } from "react-router-dom";
import { useMemo, useState } from "react";
import type { RequestForRender } from "@/pages/allRequests/models/types";
import styles from "./RequestsCalendar.module.scss";
import ruRU from "antd/locale/ru_RU";

dayjs.locale("ru");

interface RequestsCalendarProps {
    requests: RequestForRender[];
    calendarDate: Dayjs;
    onCalendarDateChange: (date: Dayjs) => void;
}

export function RequestsCalendar({
                                     requests,
                                     calendarDate,
                                     onCalendarDateChange,
        }: RequestsCalendarProps) {
    const [selectedDate, setSelectedDate] = useState<Dayjs>(
        calendarDate.locale("ru")
    );

    const selectedDayRequests = useMemo(() => {
        return requests
            .filter(r => dayjs.unix(r.startDateTimeTs).isSame(selectedDate, "day"))
            .sort((a, b) => a.startDateTimeTs - b.startDateTimeTs);
    }, [requests, selectedDate]);

    function getRequestsByDate(date: Dayjs) {
        return requests
            .filter(r => dayjs.unix(r.startDateTimeTs).isSame(date, "day"))
            .sort((a, b) => a.startDateTimeTs - b.startDateTimeTs);
    }

    function changeCalendarDate(date: Dayjs) {
        const nextDate = date.locale("ru");

        setSelectedDate(nextDate);
        onCalendarDateChange(nextDate);
    }

    function getStatusText(request: RequestForRender) {
        if (!request.isActive) return "Архив";
        if (request.isMineAsDriver) return "Водитель";
        if (request.isMineAsCandidate) return "Кандидат";
        if (request.isMineAsParticipant) return "Участник";
        return "Заявка";
    }

    function getStatusClass(request: RequestForRender) {
        if (!request.isActive) return styles.oldRequest;
        if (request.isMineAsDriver) return styles.driverRequest;
        if (request.isMineAsCandidate) return styles.candidateRequest;
        if (request.isMineAsParticipant) return styles.participantRequest;

        return styles.defaultRequest;
    }

    return (
        <ConfigProvider locale={ruRU}>
            <div className={styles.calendarLayout}>
                <Calendar
                    value={selectedDate}
                    onSelect={(date) => {
                        changeCalendarDate(date);
                    }}
                    headerRender={({ value, onChange }) => {
                        const current = value.locale("ru");

                        const prevMonth = () => {
                            const newDate = current.subtract(1, "month").locale("ru");

                            onChange(newDate);
                            changeCalendarDate(newDate);
                        };

                        const nextMonth = () => {
                            const newDate = current.add(1, "month").locale("ru");

                            onChange(newDate);
                            changeCalendarDate(newDate);
                        };

                        return (
                            <div className={styles.calendarHeader}>
                                <Button
                                    type="text"
                                    icon={<LeftOutlined />}
                                    onClick={prevMonth}
                                />

                                <div className={styles.calendarTitle}>
                                    {current.format("MMMM YYYY")}
                                </div>

                                <Button
                                    type="text"
                                    icon={<RightOutlined />}
                                    onClick={nextMonth}
                                />
                            </div>
                        );
                    }}
                    cellRender={(date, info) => {
                        if (info.type !== "date") return info.originNode;

                        const dayRequests = getRequestsByDate(date);

                        return (
                            <div className={styles.cell}>
                                {dayRequests.slice(0, 3).map(request => (
                                    <Link
                                        key={request.id}
                                        to={`/request/${request.id}`}
                                        className={`${styles.shortRequest} ${getStatusClass(request)}`}
                                        onClick={(e) => e.stopPropagation()}
                                    >
                                        <span className={styles.shortRequestTime}>
                                            {dayjs.unix(request.startDateTimeTs).format("HH:mm")}
                                        </span>

                                                                        <span className={styles.shortRequestStatus}>
                                            {getStatusText(request)}
                                        </span>
                                    </Link>
                                ))}

                                {dayRequests.length > 3 && (
                                    <div className={styles.more}>
                                        + ещё {dayRequests.length - 3}
                                    </div>
                                )}
                            </div>
                        );
                    }}
                />

                <div className={styles.timelineContainer}>
                    <h3>
                        Заявки на {selectedDate.format("DD.MM.YYYY")}
                    </h3>

                    {selectedDayRequests.length === 0 ? (
                        <Empty description="На эту дату заявок нет" />
                    ) : (
                        <Timeline
                            items={selectedDayRequests.map(request => ({
                                children: (
                                    <Link
                                        key={request.id}
                                        to={`/request/${request.id}`}
                                        className={styles.timelineItem}
                                    >
                                        <div className={styles.timelineTime}>
                                            {dayjs.unix(request.startDateTimeTs).format("HH:mm")}
                                        </div>

                                        <div className={styles.timelineRoute}>
                                            {request.startPlaceTitle} → {request.endPlaceTitle}
                                        </div>

                                        <div className={styles.timelineInfo}>
                                            <Tag>{getStatusText(request)}</Tag>
                                            <span>Свободных мест: {request.seatsLeft}</span>
                                        </div>
                                    </Link>
                                ),
                            }))}
                        />
                    )}
                </div>
            </div>
        </ConfigProvider>
    );
}