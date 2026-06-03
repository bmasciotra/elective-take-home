import { useState } from "react";
import "./createWaitlistForm.scss";

const MIN_CAPACITY = 3;
const MAX_CAPACITY = 50;

export interface CreateWaitlistFormValues {
    name: string;
    capacity: number;
    cohorts: number[]; // creators per cohort
}

export interface CreateWaitlistFormProps {
    onSubmit: (values: CreateWaitlistFormValues) => void;
    onCancel: () => void;
}

export const CreateWaitlistForm: React.FC<CreateWaitlistFormProps> = ({onSubmit, onCancel}) => {

    const [name, setName] = useState("");
    const [capacity, setCapacity] = useState(10);
    const [cohorts, setCohorts] = useState<number[]>([]);

    const totalCreators = cohorts.reduce((sum, creators) => sum + creators, 0);

    const updateCohort = (index: number, value: number) =>
        setCohorts(cohorts.map((c, i) => ( i === index ? value : c )));

    const addCohort = () => setCohorts([...cohorts, 0]);
    const removeCohort = (index: number) =>
        setCohorts(cohorts.filter((_, i) => i !== index));

    const capacityInRange = capacity >= MIN_CAPACITY && capacity <= MAX_CAPACITY;
    const cohortsWithinCapacity = cohorts.every((c) => c <= capacity);
    const canSubmit = name.trim() !== "" && capacityInRange && cohortsWithinCapacity;

    const handleSubmit = (e: React.FormEvent) => {
        e.preventDefault();

        if (!canSubmit) return;

        onSubmit({name, capacity, cohorts});
    };

    return (
        <form className="create-waitlist" onSubmit={handleSubmit}>
            <label className="create-waitlist__field">
                <span>Name</span>
                <input
                    value={name}
                    placeholder="e.g. Spring 2026 Cohorts"
                    onChange={(e) => setName(e.target.value)}
                    required/>
            </label>

            <label className="create-waitlist__field">
                <span>Cohort capacity ({MIN_CAPACITY}–{MAX_CAPACITY})</span>
                <input
                    type="number"
                    min={MIN_CAPACITY}
                    max={MAX_CAPACITY}
                    value={capacity == 0 ? "" : capacity}
                    onChange={(e) => setCapacity(Number(e.target.value))}/>
                {/* Show error if out of range */}
                {!capacityInRange && (
                    <span className="create-waitlist__error">
                        Capacity must be between {MIN_CAPACITY} and {MAX_CAPACITY}.
                    </span>
                )}
            </label>

            <div className="create-waitlist__cohorts">
                <div className="create-waitlist__cohorts-head">
                    <span>Cohorts ({totalCreators} creators)</span>
                    <button type="button" className="create-waitlist__add" onClick={addCohort}>
                        + Add cohort
                    </button>
                </div>

                {cohorts.length === 0 && (
                    <p className="create-waitlist__hint">No cohorts yet — add one to seed creators.</p>
                )}

                {cohorts.map((creators, index) => (
                    <div key={index} className="create-waitlist__cohort-row">
                        <span>#{index + 1}</span>
                        <input
                            type="number"
                            min={0}
                            max={capacity}
                            value={creators == 0 ? "" : creators}
                            onChange={(e) => updateCohort(index, Number(e.target.value))}/>
                        <button
                            type="button"
                            className="create-waitlist__remove"
                            onClick={() => removeCohort(index)}
                            aria-label="Remove cohort">
                            ×
                        </button>
                    </div>
                ))}
            </div>

            <div className="create-waitlist__actions">
                <button type="button" className="create-waitlist__btn" onClick={onCancel}>
                    Cancel
                </button>
                <button
                    type="submit"
                    className="create-waitlist__btn create-waitlist__btn--primary"
                    disabled={!canSubmit}>
                    Create
                </button>
            </div>
        </form>
    )
}
