import "./grid-tile.scss";

export interface GridTileProps {
    title: string;
    description?: string;
    action?: () => void;
}

export const GridTile: React.FC<GridTileProps> = ({title, action, description}) => {

    return (
        <div className={"grid-tile"} onClick={action}>
            <div className={"grid-tile__container"}>
                <h2>{title}</h2>
                <p>{description}</p>
            </div>
        </div>
    )
}