import "./grid.scss";
import {GridTile, type GridTileProps} from "./grid-tile/gridTile.tsx";
import { motion } from "motion/react";

export interface GridProps {
    tiles: GridTileProps[];
}

export const Grid: React.FC<GridProps> = ({tiles}) => {
    return (
        <div className={"grid"}>{
            tiles.map((tile, index) =>
                <motion.div key={`grid-tile-${index}-${tile.title}`}>
                    <GridTile
                        title={tile.title}
                        description={tile.description}
                        action={tile.action}
                    />
                </motion.div>
            )
        }
        </div>
    )
}