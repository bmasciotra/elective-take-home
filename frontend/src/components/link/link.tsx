import {NavLink} from "react-router-dom";
import "./link.scss";

export interface Link {
    href: string;
    label: string;
    icon?: string;
}

export const Link: React.FC<Link> = ({href, label, icon}) => {
    return (
        <NavLink
            to={href}
            end
            className={({isActive}) => (isActive ? "link focus" : "link")}
        >
            {
                icon && (
                    <div className="icon">
                        <img src={icon} alt={"icon"}/>
                    </div>
                )
            }
            <span>{label}</span>
        </NavLink>
    )
}
