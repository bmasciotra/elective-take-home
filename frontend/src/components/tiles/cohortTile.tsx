import "./cohort-tile.scss";
import type {Cohort} from "../../../data-access/interfaces/cohort.ts";

export interface CohortTileProps {
    cohort: Cohort
}

export const CohortTile: React.FC<CohortTileProps> = ({cohort}) => {

    return (
        <div className={"cohort-tile"}>
            <div className={"cohort-tile__container"}>
                <h2>Cohort #{cohort.order}</h2>

                <div className={"cohort-tile__stats"}>
                    <span className={"cohort-tile__stat"}>
                        <strong>{cohort.numberOfCreators}</strong> creators
                    </span>
                </div>
            </div>
        </div>
    )
}
