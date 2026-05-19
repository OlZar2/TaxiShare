import {RequestFilter, RequestListItem, RequestListItemSkeleton, RequestsHeader} from "@/shared/ui";
import { fetchActiveRequests } from "../api/client";
import { useQuery } from "@tanstack/react-query";
import commonStyles from '@/shared/styles/Common.module.scss';
import styles from './AllRequests.module.scss'
import {type ReactNode, useMemo, useState} from "react";
import type {OrderMainListItem, RequestForRender} from "@/pages/allRequests/models/types";
import dayjs from "dayjs";
import {Pagination, type PaginationProps} from "antd";
import {useAuth} from "@/shared/auth";
import {MobileFilter} from "@/shared/ui/Filter/MobileFilter.tsx";
import {useAllRequestsFiltersStore} from "@/shared/states";
import timezone from "dayjs/plugin/timezone";
import {RequestType} from "@/shared/contants";
import SteeringIcon from "@/shared/assets/steering.png"
import SearchIcon from "@/shared/assets/magnifier.png"
import {RequestsLegend} from "@/pages/myRequests/ui/RequestsLegend.tsx";

dayjs.extend(timezone);

function formatISOdayjs(s: string) {
    return dayjs.utc(s).tz('Asia/Krasnoyarsk').format('DD.MM HH:mm');
}

const PAGE_SIZE = 10;

export function AllRequests(){
    const { user } = useAuth();
    const { isPending, isError, data, error } = useQuery<OrderMainListItem[], Error, RequestForRender[]>({
        queryKey: ['requests'],
        queryFn: fetchActiveRequests,
        select: (rows) =>
            rows.map((r): RequestForRender => {
                const d = dayjs.utc(r.startDate).local();
                const startDateTs = d.startOf('day').unix();
                const startTimeTs = d.hour() * 3600 + d.minute() * 60 + d.second();
                const startDateTimeTs = d.unix();

                const participantsCount = Array.isArray(r.participantsId) ? r.participantsId.length : 0;
                const seatsLeft = Math.max(0, (r.freeSeats ?? 0) - participantsCount);

                return {
                    ...r,
                    startPlaceTitle: r.startPlaceTitle ?? "Другое",
                    endPlaceTitle: r.endPlaceTitle ?? "Другое",
                    startDateTs,
                    startTimeTs,
                    startDateTimeTs,
                    seatsLeft,
                    formattedDate: formatISOdayjs(r.startDate),
                    isMineAsDriver: isMineAsDriver(user?.id, r),
                    isMineAsParticipant: isMineAsParticipant(user?.id, r),
                    isMineAsCandidate: isMineAsCandidate(user?.id, r),
                };
            })
    });

    const activeCount = useAllRequestsFiltersStore(s => {
        return (s.startPlace != null ? 1 : 0)
            + (s.endPlace != null ? 1 : 0)
            + (s.startDateFromTs != null ? 1 : 0)
            + (s.startTimeFromTs != null ? 1 : 0)
            + (s.startDateToTs != null ? 1 : 0)
            + (s.startTimeToTs != null ? 1 : 0);
    });

    const startDateFromTs = useAllRequestsFiltersStore(s => s.startDateFromTs);
    const startDateToTs = useAllRequestsFiltersStore(s => s.startDateToTs);
    const startTimeToTs = useAllRequestsFiltersStore(s => s.startTimeToTs);
    const startTimeFromTs = useAllRequestsFiltersStore(s => s.startTimeFromTs);
    const startPlace = useAllRequestsFiltersStore(s => s.startPlace);
    const endPlace = useAllRequestsFiltersStore(s => s.endPlace);

    const [currentPage, setCurrentPage] = useState<number>(1);

    const filteredData = useMemo(() => {
        if (!data) return [];

        return data
            .filter((d) => {
                if (startPlace && d.startPlaceTitle !== startPlace) return false;
                if (endPlace && d.endPlaceTitle !== endPlace) return false;

                if (startDateFromTs != null) {
                    const fromDateTimeTs = startDateFromTs + (startTimeFromTs ?? 0);
                    if (fromDateTimeTs > (d.startDateTs + d.startTimeTs)) {
                        return false;
                    }
                } else {
                    if (startTimeFromTs != null && d.startTimeTs < startTimeFromTs) return false;
                }

                if (startDateToTs != null) {
                    const toDateTimeTs = startDateToTs + (startTimeToTs ?? 0);
                    if (toDateTimeTs < (d.startDateTs + d.startTimeTs)) {
                        return false;
                    }
                } else {
                    if (startTimeToTs != null && d.startTimeTs > startTimeToTs) return false;
                }

                return true;
            })
            .sort((a, b) => {
                const getPriority = (item: RequestForRender) => {
                    const isMine =
                        !!user?.id &&
                        (item.leaderId === user.id ||
                        item.driverId === user.id ||
                        (item.participantsId).includes(user.id) ||
                        (item.candidatesIds).includes(user.id));

                    if (isMine) return 0;
                    if (item.requestType === RequestType.ByDriver) return 1;
                    return 2;
                };

                const byPriority = getPriority(a) - getPriority(b);
                if (byPriority !== 0) return byPriority;

                return (a.startDateTimeTs ?? 0) - (b.startDateTimeTs ?? 0);
            });
    }, [
        data,
        startPlace,
        endPlace,
        startDateFromTs,
        startDateToTs,
        startTimeFromTs,
        startTimeToTs,
        user?.id,
    ]);

    const onChange: PaginationProps['onChange'] = (page) => {
        setCurrentPage(page);
    };

    function getIconByRequestType(
        requestType: number,
        isDriverSearchFeatureEnabled: boolean
    ): ReactNode {
        if (requestType === RequestType.ByDriver) {
            return <img src={SteeringIcon} alt="steering" />;
        }

        if (isDriverSearchFeatureEnabled) {
            return <img src={SearchIcon} alt="steering" />;
        }

        return undefined;
    }

    function getIconTitleByRequestType(
        requestType: number,
        isDriverSearchFeatureEnabled: boolean
    ): string | undefined {
        if (requestType === RequestType.ByDriver) {
            return "Эта заявка создана водителем. Поездку выполнит пользователь приложения на личном автомобиле"
        }

        if (isDriverSearchFeatureEnabled) {
            return "На эту заявку могут откликаться пользователи приложения с личным автомобилем"
        }

        return undefined;
    }

    if (isPending) {
        return <div className={commonStyles.content}>
            {Array.from({ length: 10 }).map((_, i) => (
                <RequestListItemSkeleton key={i} />
            ))}
        </div>
    }

    if (isError) {
        return <span>Error: {error.message}</span>
    }

    function isMineAsParticipant(userId: string | undefined, request: OrderMainListItem){
        return !!userId && (request.leaderId == userId || request.participantsId.includes(userId))
    }

    function isMineAsCandidate(userId: string | undefined, request: OrderMainListItem){
        return !!userId && (request.candidatesIds.includes(userId) && request.driverId != userId)
    }

    function isMineAsDriver(userId: string | undefined, request: OrderMainListItem){
        return !!userId && request.driverId == userId
    }

    return(
        <div className={commonStyles.content}>
            <div className={styles.requestsFilterContainer}>
                <RequestFilter useStore={useAllRequestsFiltersStore}/>
                <MobileFilter useStore={useAllRequestsFiltersStore}/>
            </div>
            <RequestsLegend/>
            <div className={styles.requestsTableContainer}>
                <RequestsHeader/>
                {filteredData.length != 0 ? <div className={styles.requestsContainer}>
                    {filteredData?.slice(PAGE_SIZE * (currentPage - 1), (PAGE_SIZE * currentPage)).map(r => {
                        return <RequestListItem
                            id={r.id}
                            icon={getIconByRequestType(r.requestType, r.isDriverSearchFeatureEnabled)}
                            iconTitle={getIconTitleByRequestType(r.requestType, r.isDriverSearchFeatureEnabled)}
                            startPlaceTitle={r.startPlaceTitle}
                            endPlaceTitle={r.endPlaceTitle}
                            startDate={r.formattedDate}
                            seatsLeft={r.seatsLeft}
                            isMineActive={user?.id ? r.leaderId == user?.id || r.participantsId.includes(user?.id) : false}
                            participantsCount={r.participantsId.length}
                            isMineAsDriver={r.isMineAsDriver}
                            isMineAsParticipant={r.isMineAsParticipant}
                            isMineAsCandidate={r.isMineAsCandidate}
                        />
                    })}
                </div> : activeCount != 0 ? <p className={styles.notFoundText}>Не нашлось заявок по данному фильтру</p> : <p className={styles.notFoundText}>Сейчас нет активных заявок</p>}
                {(filteredData.length / PAGE_SIZE > 1) && <div className={styles.paginationContainer}>
                    <Pagination simple current={currentPage} total={filteredData.length} pageSize={PAGE_SIZE}
                                align="end" onChange={onChange}/>
                </div>}
            </div>
        </div>
    )
}