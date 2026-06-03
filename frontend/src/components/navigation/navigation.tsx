import {MainRoutes} from "../../constants/routes/mainRoutes.ts";
import {MainPages} from "../../constants/routes/mainPages.ts";
import {Link} from "../link/link.tsx";

// Images/Icon Assets

import dashboardIcon from "../../../public/dashboard.svg";
import cohorts from "../../../public/cohorts.svg";

import "./navigation.scss";

export const Navigation = () => {
    return (
        <nav className="navigation">
            <div className="navigation__container">
                <Link
                    icon={dashboardIcon}
                    label={"Dashboard"}
                    href={MainRoutes[MainPages.Home]}/>
                <Link
                    icon={cohorts}
                    label={"Cohorts"}
                    href={MainRoutes[MainPages.Cohorts]}/>
                <Link
                    icon={dashboardIcon}
                    label={"Waitlist"}
                    href={MainRoutes[MainPages.Waitlist]}/>
            </div>
        </nav>
    )
}
