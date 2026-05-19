import {useQuery} from "@tanstack/react-query";
import {fetchIsUserInRequest} from "@/pages/requestCard/api/client.ts";
import {useParams} from "react-router-dom";
import styles from "@/pages/requestCard/ui/RequestCard.module.scss";
import axios from "axios";
import {RequestCardAsGuest} from "@/pages/requestCard/ui/guest/RequestCardAsGuest.tsx";
import {RequestCardAsParticipantNew} from "@/pages/requestCard/ui/participant/RequestCardAsParticipant.tsx";

export function RequestCardPage(){
    const { requestId } = useParams();
    const { isPending, isError, data, error } = useQuery({
        queryKey: ['isInRequest', requestId],
        queryFn: async ({ queryKey: [, id] }) => {
            try {
                return await fetchIsUserInRequest(id!);
            } catch (err: any) {
                if (axios.isAxiosError(err) && (err.status === 401) ) {
                    return false;
                }
                throw err;
            }
        },
        staleTime: 0,
    });

    if (isPending) {
        return <div className={styles.skeletonCard}></div>
    }

    if (isError) {
        return <span>Error: {error.message}</span>
    }

    if(data)
    {
        return <RequestCardAsParticipantNew/>
    }
    else{
        return <RequestCardAsGuest/>
    }
}