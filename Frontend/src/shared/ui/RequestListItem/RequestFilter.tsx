import styles from './RequestListItem.module.scss'
import {DatePicker, Select} from "antd";
import {useLists} from "@/shared/lists";
import dayjs, {type Dayjs} from "dayjs";
import {type FiltersState} from "@/shared/states";
import type {UseBoundStore} from "zustand/react";
import type {StoreApi} from "zustand/vanilla";

const { RangePicker } = DatePicker;

interface RequestFilterProps
{
    useStore: UseBoundStore<StoreApi<FiltersState>>
}

export function RequestFilter({useStore}: RequestFilterProps){
    const { places } = useLists();

    const startDateFromTs = useStore(s => s.startDateFromTs);
    const setStartDateFromTs = useStore(s => s.setStartDateFromTs);

    const startDateToTs = useStore(s => s.startDateToTs);
    const setStartDateToTs = useStore(s => s.setStartDateToTs);

    const startTimeToTs = useStore(s => s.startTimeToTs);
    const setStartTimeToTs = useStore(s => s.setStartTimeToTs);

    const startTimeFromTs = useStore(s => s.startTimeFromTs);
    const setStartTimeFromTs = useStore(s => s.setStartTimeFromTs);

    const startPlace = useStore(s => s.startPlace);
    const setStartPlace = useStore(s => s.setStartPlace);

    const endPlace = useStore(s => s.endPlace);
    const setEndPlace = useStore(s => s.setEndPlace);

    const handleStartPlaceChange = (value: string) => {
        setStartPlace(value);
    }

    const handleEndPlaceChange = (value: string) => {
        setEndPlace(value);
    }

    const onRangeChange = (dates: null | (Dayjs | null)[]) => {
        if(dates != null){
            const [from, to] = dates as [Dayjs | null, Dayjs | null];

            setStartDateFromTs(from != null ? from.startOf('day').unix() : null);
            setStartDateToTs(to != null ? to.startOf('day').unix() : null);

            setStartTimeFromTs(from != null ? from.hour() * 60 + from.minute() : null);
            setStartTimeToTs(to != null ? to.hour() * 60 + to.minute() : null);
        }
        else{
            setStartDateFromTs(null);
            setStartDateToTs(null);
            setStartTimeFromTs(null);
            setStartTimeToTs(null);
        }
    }

    function timestampToRange() {
        const range : [(Dayjs | null),(Dayjs | null)]= [null, null];

        if(startDateFromTs != null || startTimeFromTs != null){
            range[0] = dayjs.unix((startDateFromTs ?? 0) + (startTimeFromTs ?? 0))
        }
        if(startDateToTs != null || startTimeToTs != null){
            range[1] = dayjs.unix((startDateToTs ?? 0) + (startTimeToTs ?? 0))
        }

        return range;
    }

    return (
        <div className={`${styles.filterContainer}`}>
            <div className={`${styles.startPlaceColumn} ${styles.filterColumn}`}>
                <div className={styles.filterTitle}>Место старта:</div>
                <Select
                    onChange={handleStartPlaceChange}
                    className={styles.filterInput}
                    value={startPlace}
                    options={[{value: null, label: "Неважно"}, ...places.map(p => ({value: p.name, label: p.name})), {value: "Другое", label: "Другое"}]}
                />
            </div>
            <div className={`${styles.endPlaceColumn} ${styles.filterColumn}`}>
                <div className={styles.filterTitle}>Место приезда:</div>
                <Select
                    onChange={handleEndPlaceChange}
                    className={styles.filterInput}
                    value={endPlace}
                    options={[{value: null, label: "Неважно"}, ...places.map(p => ({value: p.name, label: p.name})), {value: "Другое", label: "Другое"}]}
                />
            </div>
            <div className={`${styles.startDateColumn} ${styles.filterColumn}`}>
                <div className={styles.filterTitle}>Время старта:</div>
                <RangePicker
                    placeholder={['От', 'До']}
                    value={timestampToRange()}
                    onChange={onRangeChange}
                    className={styles.filterInput}
                    popupClassName={styles.rangePickerPopup}
                    showTime={{ format: 'HH:mm' }}
                    format="DD-MM HH:mm"
                />
            </div>
        </div>)
}