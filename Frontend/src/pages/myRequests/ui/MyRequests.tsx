import { useQuery } from "@tanstack/react-query";
import type { OrderMainListItem, RequestForRender } from "@/pages/allRequests/models/types";
import dayjs from "dayjs";
import utc from "dayjs/plugin/utc";
import timezone from "dayjs/plugin/timezone";
import { useMemo, useState } from "react";
import { Pagination, Segmented, type PaginationProps } from "antd";

import {
    fetchMyRequestsCalendar,
    fetchMyRequestsPage,
} from "@/pages/myRequests/api/client.ts";

import commonStyles from "@/shared/styles/Common.module.scss";
import { RequestFilter, RequestListItem, RequestListItemSkeleton, RequestsHeader } from "@/shared/ui";
import styles from "@/pages/allRequests/ui/AllRequests.module.scss";
import { useMyRequestsFiltersStore } from "@/shared/states/requestsFilter/myRequestsFilter.ts";
import { MobileFilter } from "@/shared/ui/Filter/MobileFilter.tsx";
import { useAuth } from "@/shared/auth";
import { RequestsLegend } from "@/pages/myRequests/ui/RequestsLegend.tsx";
import { RequestsCalendar } from "@/pages/myRequests/ui/RequestCalendar.tsx";

dayjs.extend(utc);
dayjs.extend(timezone);

function formatISOdayjs(s: string) {
    return dayjs.utc(s).tz("Asia/Krasnoyarsk").format("DD.MM HH:mm");
}

const PAGE_SIZE = 10;

export function MyRequests() {
    const { user } = useAuth();

    const [viewMode, setViewMode] = useState<"list" | "calendar">("list");
    const [currentPage, setCurrentPage] = useState<number>(1);
    const [calendarDate, setCalendarDate] = useState(dayjs());

    const startDateFromTs = useMyRequestsFiltersStore(s => s.startDateFromTs);
    const startDateToTs = useMyRequestsFiltersStore(s => s.startDateToTs);
    const startTimeToTs = useMyRequestsFiltersStore(s => s.startTimeToTs);
    const startTimeFromTs = useMyRequestsFiltersStore(s => s.startTimeFromTs);
    const startPlace = useMyRequestsFiltersStore(s => s.startPlace);
    const endPlace = useMyRequestsFiltersStore(s => s.endPlace);

    const activeFiltersCount = useMyRequestsFiltersStore(s => {
        return (s.startPlace != null ? 1 : 0)
            + (s.endPlace != null ? 1 : 0)
            + (s.startDateFromTs != null ? 1 : 0)
            + (s.startTimeFromTs != null ? 1 : 0)
            + (s.startDateToTs != null ? 1 : 0)
            + (s.startTimeToTs != null ? 1 : 0);
    });

    const listQuery = useQuery({
        queryKey: ["my-requests", "list", currentPage, PAGE_SIZE],
        queryFn: () => fetchMyRequestsPage({
            pageNumber: currentPage,
            pageSize: PAGE_SIZE,
        }),
        enabled: viewMode === "list",
        placeholderData: previousData => previousData,
    });

    const calendarQuery = useQuery({
        queryKey: [
            "my-requests",
            "calendar",
            calendarDate.year(),
            calendarDate.month() + 1,
        ],
        queryFn: () => fetchMyRequestsCalendar({
            year: calendarDate.year(),
            month: calendarDate.month() + 1,
        }),
        enabled: viewMode === "calendar",
    });

    function isMineAsParticipant(userId: string | undefined, request: OrderMainListItem) {
        return !!userId && (
            request.leaderId === userId ||
            request.participantsId.includes(userId)
        );
    }

    function isMineAsCandidate(userId: string | undefined, request: OrderMainListItem) {
        return !!userId && (
            request.candidatesIds.includes(userId) &&
            request.driverId !== userId
        );
    }

    function isMineAsDriver(userId: string | undefined, request: OrderMainListItem) {
        return !!userId && request.driverId === userId;
    }

    function mapRequestForRender(r: OrderMainListItem): RequestForRender {
        const d = dayjs.utc(r.startDate).local();

        const startDateTs = d.startOf("day").unix();
        const startTimeTs = d.hour() * 3600 + d.minute() * 60 + d.second();
        const startDateTimeTs = d.unix();

        const participantsCount = Array.isArray(r.participantsId)
            ? r.participantsId.length
            : 0;

        const seatsLeft = Math.max(0, (r.freeSeats ?? 0) - participantsCount);

        return {
            ...r,
            startDateTs,
            startTimeTs,
            startDateTimeTs,
            isActive: dayjs.utc(r.startDate).isAfter(dayjs.utc()),
            seatsLeft,
            formattedDate: formatISOdayjs(r.startDate),
            isMineAsDriver: isMineAsDriver(user?.id, r),
            isMineAsParticipant: isMineAsParticipant(user?.id, r),
            isMineAsCandidate: isMineAsCandidate(user?.id, r),
            startPlaceTitle: r.startPlaceTitle ?? "Другое",
            endPlaceTitle: r.endPlaceTitle ?? "Другое",
        };
    }

    function applyClientFilters(rows: RequestForRender[]) {
        return rows.filter((d) => {
            if (startPlace && d.startPlaceTitle !== startPlace) return false;
            if (endPlace && d.endPlaceTitle !== endPlace) return false;

            if (startDateFromTs != null) {
                const fromDateTimeTs = startDateFromTs + (startTimeFromTs ?? 0);

                if (fromDateTimeTs > d.startDateTs + d.startTimeTs) {
                    return false;
                }
            } else {
                if (startTimeFromTs != null && d.startTimeTs < startTimeFromTs) {
                    return false;
                }
            }

            if (startDateToTs != null) {
                const toDateTimeTs = startDateToTs + (startTimeToTs ?? 0);

                if (toDateTimeTs < d.startDateTs + d.startTimeTs) {
                    return false;
                }
            } else {
                if (startTimeToTs != null && d.startTimeTs > startTimeToTs) {
                    return false;
                }
            }

            return true;
        });
    }

    const listData = useMemo(() => {
        if (!listQuery.data) return [];

        return applyClientFilters(
            listQuery.data.items.map(mapRequestForRender)
        ).sort((a, b) => {
            return (b.startDateTimeTs ?? 0) - (a.startDateTimeTs ?? 0);
        });
    }, [
        listQuery.data,
        user?.id,
        startPlace,
        endPlace,
        startDateFromTs,
        startDateToTs,
        startTimeFromTs,
        startTimeToTs,
    ]);

    const calendarData = useMemo(() => {
        if (!calendarQuery.data) return [];

        return applyClientFilters(
            calendarQuery.data.map(mapRequestForRender)
        ).sort((a, b) => {
            return (a.startDateTimeTs ?? 0) - (b.startDateTimeTs ?? 0);
        });
    }, [
        calendarQuery.data,
        user?.id,
        startPlace,
        endPlace,
        startDateFromTs,
        startDateToTs,
        startTimeFromTs,
        startTimeToTs,
    ]);

    const isPending =
        viewMode === "list"
            ? listQuery.isPending
            : calendarQuery.isPending;

    const isError =
        viewMode === "list"
            ? listQuery.isError
            : calendarQuery.isError;

    const error =
        viewMode === "list"
            ? listQuery.error
            : calendarQuery.error;

    const onChange: PaginationProps["onChange"] = (page) => {
        setCurrentPage(page);
    };

    const paginationTotal = listQuery.data?.total

    if (isPending) {
        return (
            <div className={commonStyles.content}>
                {Array.from({ length: 10 }).map((_, i) => (
                    <RequestListItemSkeleton key={i} />
                ))}
            </div>
        );
    }

    if (isError) {
        return <span>Error: {error?.message}</span>;
    }

    return (
        <div className={commonStyles.content}>
            <div className={styles.requestsFilterContainer}>
                <RequestFilter useStore={useMyRequestsFiltersStore} />
                <MobileFilter useStore={useMyRequestsFiltersStore} />
            </div>

            <RequestsLegend showLasts={true} />

            <Segmented
                value={viewMode}
                onChange={(value) => {
                    const nextMode = value as "list" | "calendar";
                    setViewMode(nextMode);

                    if (nextMode === "list") {
                        setCurrentPage(1);
                    }
                }}
                options={[
                    { label: "Список", value: "list" },
                    { label: "Календарь", value: "calendar" },
                ]}
            />

            {viewMode === "calendar" ? (
                <RequestsCalendar
                    requests={calendarData}
                    calendarDate={calendarDate}
                    onCalendarDateChange={setCalendarDate}
                />
            ) : (
                <>
                    <RequestsHeader />

                    {listData.length !== 0 ? (
                        <div className={styles.requestsContainer}>
                            {listData.map(r => (
                                <RequestListItem
                                    key={r.id}
                                    id={r.id}
                                    startPlaceTitle={r.startPlaceTitle ?? "Другое"}
                                    endPlaceTitle={r.endPlaceTitle ?? "Другое"}
                                    startDate={r.formattedDate}
                                    seatsLeft={r.seatsLeft}
                                    isMineActive={r.isActive}
                                    isMineOld={r.isActive === false}
                                    participantsCount={r.participantsId.length}
                                    isMineAsDriver={r.isMineAsDriver}
                                    isMineAsParticipant={r.isMineAsParticipant}
                                    isMineAsCandidate={r.isMineAsCandidate}
                                />
                            ))}
                        </div>
                    ) : activeFiltersCount !== 0 ? (
                        <p className={styles.notFoundText}>
                            Не нашлось заявок по данному фильтру
                        </p>
                    ) : (
                        <p className={styles.notFoundText}>
                            У вас нет заявок
                        </p>
                    )}

                    {(currentPage > 1 || listQuery.data?.hasNextPage) && (
                        <div className={styles.paginationContainer}>
                            <Pagination
                                simple
                                current={currentPage}
                                total={paginationTotal}
                                pageSize={PAGE_SIZE}
                                align="end"
                                onChange={onChange}
                            />
                        </div>
                    )}
                </>
            )}
        </div>
    );
}