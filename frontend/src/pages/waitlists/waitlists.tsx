import {useEffect, useMemo, useState} from "react";
import {PageWrapper} from "../../components/page-wrapper/pageWrapper.tsx";
import {useApiClient} from "../../../hooks/apiClient.ts";
import type {WaitinglistDto} from "../../../data-access/interfaces/waitingList.ts";
import {WaitlistTile} from "../../components/tiles/waitlistTile.tsx";
import {Dialog} from "../../components/dialog/dialog.tsx";
import {CreateWaitlistForm, type CreateWaitlistFormValues} from "../../components/waitlist/createWaitlistForm.tsx";
import {useLoading} from "../../providers/loading/loadingProvider.tsx";

import "./waitlists.scss";

export const Waitlists: React.FC = () => {

    const [waitingLists, setWaitingList] = useState<WaitinglistDto[]>([]);
    const [totalCreators, setTotalCreators] = useState(0);
    const [query, setQuery] = useState("");
    const [activeQuery, setActiveQuery] = useState("");
    const [isCreateOpen, setCreateOpen] = useState(false);

    const api = useApiClient();
    const {startLoading, stopLoading} = useLoading();

    const loadWaitlists = () => {
        startLoading();
        Promise.all([api.getAllWaitlist(), api.getAllCreatorsInWaitlist()])
            .then(([waitlists, allCreators]) => {
                setWaitingList(waitlists);
                setTotalCreators(allCreators);
            })
            .finally(stopLoading);
    };

    useEffect(() => {
        loadWaitlists();
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, []);

    const filtered = useMemo(
        () => waitingLists.filter(list =>
            list.waitlist.name.toLowerCase().includes(activeQuery.trim().toLowerCase())
        ),
        [waitingLists, activeQuery]
    );

    const handleSearch = () => setActiveQuery(query);

    const handleCreate = async (values: CreateWaitlistFormValues) => {
        await api.createWaitlist(values.name, values.capacity, values.cohorts);
        setCreateOpen(false);
        loadWaitlists();
    };

    const handleAddCreators = async (waitlistId: string, amount: number) => {
        await api.addCreatorsToWaitlist(waitlistId, amount);
        loadWaitlists();
    }

    const handleDequeueCreators = async (waitlistId: string, amount: number) => {
        await api.dequeueCreators(waitlistId, amount);
        loadWaitlists();
    }

    const handleDeleteWaitlist = async (waitlistId: string) => {
        await api.deleteWaitlist(waitlistId);
        loadWaitlists();
    }

    return (
        <PageWrapper>
            <div className="waitlists">
                <header className="waitlists__header">
                    <div className="waitlists__title">
                        <h1>Waitlists</h1>
                        <p>View and manage your cohort waitlists</p>
                    </div>
                    <div className="waitlists__actions">
                        <div className="waitlists__badge">
                            <p>Total Creators Waiting</p>
                            <p>{totalCreators}</p>
                        </div>

                        <button
                            className="waitlists__btn waitlists__btn--primary"
                            onClick={() => setCreateOpen(true)}>
                            + Create
                        </button>
                    </div>

                </header>

                <div className="waitlists__toolbar">
                    <input
                        className="waitlists__search"
                        value={query}
                        placeholder="Search waitlists by name…"
                        onChange={(e) => setQuery(e.target.value)}
                        onKeyDown={(e) => e.key === "Enter" && handleSearch()}/>
                    <button className="waitlists__btn" onClick={handleSearch}>
                        Search
                    </button>
                </div>

                <div className="waitlists__grid">
                    {filtered.length > 0 ? (
                        filtered.map(list =>
                            <WaitlistTile
                                key={list.waitlist.id}
                                waitinglist={list}
                                addAction={handleAddCreators}
                                dequeueAction={handleDequeueCreators}
                                deleteAction={handleDeleteWaitlist}/>)
                    ) : (
                        <p className="waitlists__empty">No waitlists found.</p>
                    )}
                </div>
            </div>

            <Dialog
                open={isCreateOpen}
                title="Create waitlist"
                onClose={() => setCreateOpen(false)}>
                <CreateWaitlistForm
                    onSubmit={handleCreate}
                    onCancel={() => setCreateOpen(false)}/>
            </Dialog>
        </PageWrapper>
    )
}
