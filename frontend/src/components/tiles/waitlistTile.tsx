import { useState } from "react";
import type { WaitinglistDto } from "../../../data-access/interfaces/waitingList.ts";
import { Dialog } from "../dialog/dialog.tsx";
import "./waitlist-tile.scss";

export interface WaitinglistTileProps {
    waitinglist: WaitinglistDto;
    addAction: (waitlistId: string, amount: number) => void;
    dequeueAction: (waitlistId: string, amount: number) => void;
    deleteAction: (waitlistId: string) => void;
}

type CreatorAction = "add" | "dequeue";

export const WaitlistTile: React.FC<WaitinglistTileProps> = ({ waitinglist, addAction, dequeueAction, deleteAction }) => {

    const [isOpen, setOpen] = useState(false);
    const [isDeleteOpen, setDeleteOpen] = useState(false);
    const [mode, setMode] = useState<CreatorAction>("add");
    const [amount, setAmount] = useState("1");

    const openDialog = (next: CreatorAction) => {
        setMode(next);
        setOpen(true);
    };

    const handleSubmit = (e: React.SyntheticEvent<HTMLFormElement>) => {
        e.preventDefault();
        const action = mode === "add" ? addAction : dequeueAction;
        action(waitinglist.waitlist.id, Number(amount));
        setOpen(false);
        setAmount("1");
    };

    const handleDelete = () => {
        deleteAction(waitinglist.waitlist.id);
        setDeleteOpen(false);
    };

    return (
        <>
            <div className={"waitlist-tile"}>
                <div className={"waitlist-tile__container"}>
                    <h2>{waitinglist.waitlist.name}</h2>
                    <p>Number of creators waiting: <span className="strong">{waitinglist.creatorsWaiting}</span></p>
                    <div className="waitlist-tile__footer">
                        <div className="waitlist-tile__meta">
                            <span className="waitlist-tile__stat">
                                <strong>{waitinglist.waitlist.entries?.length ?? 0}</strong> cohorts
                            </span>
                            <span className="waitlist-tile__stat">
                                <strong>{waitinglist.waitlist.capacity}</strong> per cohort (max 50)
                            </span>
                        </div>
                        <div className="waitlist-tile__actions">
                            <button
                                type="button"
                                className="waitlist-tile__btn waitlist-tile__btn--danger"
                                onClick={() => setDeleteOpen(true)}>
                                Delete
                            </button>
                            <button
                                type="button"
                                className="waitlist-tile__btn waitlist-tile__btn--primary"
                                onClick={() => openDialog("add")}>
                                Add Creators
                            </button>
                            <button
                                type="button"
                                className="waitlist-tile__btn waitlist-tile__btn--secondary"
                                onClick={() => openDialog("dequeue")}>
                                Dequeue Creators
                            </button>
                        </div>
                    </div>
                </div>
            </div>

            <Dialog
                open={isOpen}
                title={mode === "add"
                    ? `Add creators to ${waitinglist.waitlist.name}`
                    : `Dequeue creators from ${waitinglist.waitlist.name}`}
                onClose={() => setOpen(false)}>
                <form className={`creators-form creators-form--${mode}`} onSubmit={handleSubmit}>
                    <label className="creators-form__field">
                        <span>Number of creators to {mode}</span>
                        <input
                            type="number"
                            min={1}
                            value={amount}
                            autoFocus
                            onChange={(e) => setAmount(e.target.value)} />
                    </label>
                    <div className="creators-form__actions">
                        <button
                            type="button"
                            className="creators-form__btn"
                            onClick={() => setOpen(false)}>
                            Cancel
                        </button>
                        <button
                            type="submit"
                            className={`creators-form__btn creators-form__btn--${mode === "add" ? "primary" : "secondary"}`}>
                            {mode === "add" ? "Add" : "Dequeue"}
                        </button>
                    </div>
                </form>
            </Dialog>

            <Dialog
                open={isDeleteOpen}
                title={`Delete ${waitinglist.waitlist.name}`}
                onClose={() => setDeleteOpen(false)}>
                <div className="delete-confirm">
                    <p>Are you sure you want to delete the waitlist?</p>
                    <div className="creators-form__actions">
                        <button
                            type="button"
                            className="creators-form__btn"
                            onClick={() => setDeleteOpen(false)}>
                            Cancel
                        </button>
                        <button
                            type="button"
                            className="creators-form__btn creators-form__btn--danger"
                            onClick={handleDelete}>
                            Delete
                        </button>
                    </div>
                </div>
            </Dialog>
        </>
    )
}
