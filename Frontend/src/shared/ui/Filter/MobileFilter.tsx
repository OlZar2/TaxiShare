import styles from './MobileFilter.module.scss'
import {FilterOutlined} from "@ant-design/icons";
import {Badge, Button, DatePicker, Drawer, Select} from "antd";
import {useState} from "react";
import dayjs, {type Dayjs} from "dayjs";
import {useLists} from "@/shared/lists";
import {type FiltersState} from "@/shared/states";
import {MobileTimePicker} from "@/shared/ui";
import type {UseBoundStore} from "zustand/react";
import type {StoreApi} from "zustand/vanilla";

interface MobileFilterProps {
    useStore: UseBoundStore<StoreApi<FiltersState>>
}

export function MobileFilter({useStore}: MobileFilterProps) {
    const [open, setOpen] = useState(false);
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

    const reset = useStore(s => s.reset);

    const startTimeFromInputValue = startTimeFromTs == null ? "" : secondsToTimeString(startTimeFromTs);
    const startTimeToInputValue = startTimeToTs == null ? "" : secondsToTimeString(startTimeToTs);

    const showFromDatePickerWarning = Boolean(startTimeFromTs && !startDateFromTs)
    const showToDatePickerWarning = Boolean(startTimeToTs && !startDateToTs)


    const activeCount = useStore(s => {
        return (s.startPlace != null ? 1 : 0)
            + (s.endPlace != null ? 1 : 0)
            + (s.startDateFromTs != null ? 1 : 0)
            + (s.startTimeFromTs != null ? 1 : 0)
            + (s.startDateToTs != null ? 1 : 0)
            + (s.startTimeToTs != null ? 1 : 0);
    });

    const onOpen = () => {
        setOpen(true);
    };

    const onClose = () => {
        setOpen(false);
    };

    const handleStartPlaceChange = (value: string) => {
        setStartPlace(value);
    }

    const handleEndPlaceChange = (value: string) => {
        setEndPlace(value);
    }

    function handleStartDateFromChange(date: Dayjs | null): void {
        setStartDateFromTs(date != null ? date.unix() : null);
        if(startTimeFromInputValue == ""){
            setStartTimeFromTs(0);
        }
    }

    function handleStartDateToChange(date: Dayjs | null): void {
        setStartDateToTs(date != null ? date.unix() : null);
        if(startTimeToInputValue == ""){
            setStartTimeToTs(86340);
        }
    }

    function handleStartTimeFromChange(time: number | null): void {
        setStartTimeFromTs(time);
    }

    function handleStartTimeToChange(time: number | null): void {
        setStartTimeToTs(time);
    }

    function pad2(n: number) {
        return String(n).padStart(2, "0");
    }

    function secondsToTimeString(seconds: number) {
        const h = Math.floor(seconds / 3600);
        const m = Math.floor((seconds % 3600) / 60);
        return `${pad2(h)}:${pad2(m)}`;
    }

    return (
        <>
            <div className={styles.mobileFilterButtonContainer} onClick={onOpen}>
                <FilterOutlined/>
                <Badge count={activeCount} size={"small"}>
                    Фильтры
                </Badge>
            </div>
            <Drawer
                className={styles.mobileFilterDrawer}
                title={`Фильтры`}
                placement="right"
                height={"1000px"}
                onClose={onClose}
                open={open}
            >
                <div className={styles.mobileFilterInputContainer}>
                    <p className={styles.mobileFilterInputTitle}>Место старта</p>
                    <Select
                        onChange={handleStartPlaceChange}
                        className={styles.mobileFilterInput}
                        value={startPlace}
                        options={[{value: null, label: "Неважно"}, ...places.map(p => ({
                            value: p.name,
                            label: p.name
                        })), {value: "Другое", label: "Другое"}]}
                    />
                </div>

                <div className={styles.mobileFilterInputContainer}>
                    <p className={styles.mobileFilterInputTitle}>Место приезда</p>
                    <Select
                        onChange={handleEndPlaceChange}
                        className={styles.mobileFilterInput}
                        value={endPlace}
                        options={[{value: null, label: "Неважно"}, ...places.map(p => ({
                            value: p.name,
                            label: p.name
                        })), {value: "Другое", label: "Другое"}]}
                    />
                </div>

                <div className={styles.mobileFilterInputContainer}>
                    <p className={styles.mobileFilterInputTitle}>Дата от</p>
                    <DatePicker
                        value={startDateFromTs != null ? dayjs.unix(startDateFromTs) : null}
                        className={styles.mobileFilterInput}
                        onChange={handleStartDateFromChange}
                        placeholder={"Дата от"}
                        inputReadOnly={true}
                        format="DD-MM"
                    />
                    {showFromDatePickerWarning && <p className={styles.filterMessage}>Заполните дату для корректной работы фильтра</p>}
                </div>

                <div className={styles.mobileFilterInputContainer}>
                    <p className={styles.mobileFilterInputTitle}>Время от</p>
                    <MobileTimePicker className={styles.mobileFilterInput} value={startTimeFromInputValue} onChange={handleStartTimeFromChange}/>
                </div>

                <div className={styles.mobileFilterInputContainer}>
                    <p className={styles.mobileFilterInputTitle}>Дата до</p>
                    <DatePicker
                        placeholder={"Дата до"}
                        value={startDateToTs != null ? dayjs.unix(startDateToTs) : null}
                        className={styles.mobileFilterInput}
                        onChange={handleStartDateToChange}
                        inputReadOnly={true}
                        format="DD-MM"
                    />
                    {showToDatePickerWarning && <p className={styles.filterMessage}>Заполните дату для корректной работы фильтра</p>}
                </div>

                <div className={styles.mobileFilterInputContainer}>
                    <p className={styles.mobileFilterInputTitle}>Время до</p>
                    <MobileTimePicker className={styles.mobileFilterInput} value={startTimeToInputValue} onChange={handleStartTimeToChange}/>
                </div>

                <div className={styles.mobileFilterActionsContainer}>
                    <Button color="green" variant="solid" className={styles.createRequestButton} onClick={onClose}>
                        Применить
                    </Button>
                    <Button color="red" variant="outlined" className={styles.createRequestButton} onClick={reset}>
                        Сбросить все
                    </Button>
                </div>
            </Drawer>
        </>);
}