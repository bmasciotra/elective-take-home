import {useEffect, useMemo, useState} from "react";
import {PageWrapper} from "../../components/page-wrapper/pageWrapper.tsx";
import {useApiClient} from "../../../hooks/apiClient.ts";
import type {CohortDto} from "../../../data-access/interfaces/cohort.ts";
import type {WaitinglistDto} from "../../../data-access/interfaces/waitingList.ts";
import {CohortTile} from "../../components/tiles/cohortTile.tsx";
import {useLoading} from "../../providers/loading/loadingProvider.tsx";
import "./cohorts.scss";

interface CohortGroup {
    waitlistId: string;
    name: string;
    cohorts: CohortDto[];
    totalCreators: number;
}

export const Cohorts: React.FC = () => {

    const [cohorts, setCohorts] = useState<CohortDto[]>([]);
    const [waitlists, setWaitlists] = useState<WaitinglistDto[]>([]);
    const [query, setQuery] = useState("");

    const api = useApiClient();
    const {startLoading, stopLoading} = useLoading();

    useEffect(() => {
        startLoading();
        api.getAllCohorts().then(setCohorts).finally(stopLoading);
        api.getAllWaitlist().then(setWaitlists).finally(stopLoading);
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, []);

    const groups = useMemo<CohortGroup[]>(() => {
        const nameById = new Map(waitlists.map(w => [w.waitlist.id, w.waitlist.name]));

        // Bucket every cohort under its parent waitlist id
        const byWaitlist = new Map<string, CohortDto[]>();
        for (const dto of cohorts) {
            const bucket = byWaitlist.get(dto.waitlistId) ?? [];
            bucket.push(dto);
            byWaitlist.set(dto.waitlistId, bucket);
        }

        const sorter = (a: CohortDto, b: CohortDto) =>
            b.cohort.order - a.cohort.order;

        return Array.from(byWaitlist.entries())
            .map(([waitlistId, bucket]) => ({
                waitlistId,
                name: nameById.get(waitlistId) ?? `Waitlist ${waitlistId.slice(0, 8)}`,
                cohorts: [...bucket].sort(sorter),
                totalCreators: bucket.reduce((sum, d) => sum + d.cohort.numberOfCreators, 0),
            }))
            .filter(g => g.name.toLowerCase().includes(query.trim().toLowerCase()))
            .sort((a, b) => a.name.localeCompare(b.name));
    }, [cohorts, waitlists, query]);

    return (
        <PageWrapper>
            <div className="cohorts">
                <header className="cohorts__header">
                    <div className="cohorts__title">
                        <h1>Cohorts</h1>
                        <p>Cohorts grouped by waitlist, in queue order</p>
                    </div>
                </header>

                <div className="cohorts__toolbar">
                    <input
                        className="cohorts__search"
                        value={query}
                        placeholder="Search by waitlist name…"
                        onChange={(e) => setQuery(e.target.value)}/>
                </div>

                {groups.length > 0 ? (
                    <div className="cohorts__groups">
                        {groups.map(group => (
                            <section key={group.waitlistId} className="cohorts__group">
                                <div className="cohorts__group-head">
                                    <h2>{group.name}</h2>
                                    <span className="cohorts__group-meta">
                                        {group.cohorts.length} cohorts · {group.totalCreators} creators
                                    </span>
                                </div>
                                <div className="cohorts__queue">
                                    {group.cohorts.map(dto =>
                                        <CohortTile key={dto.cohort.id} cohort={dto.cohort}/>)}
                                </div>
                            </section>
                        ))}
                    </div>
                ) : (
                    <p className="cohorts__empty">No cohorts found.</p>
                )}
            </div>
        </PageWrapper>
    )
}
