import {useNavigate} from "react-router-dom";
import {PageWrapper} from "../../components/page-wrapper/pageWrapper.tsx";
import {TextBlock} from "../../components/text-block/textBlock.tsx";
import {Grid} from "../../components/grid/grid.tsx";
import {MainRoutes} from "../../constants/routes/mainRoutes.ts";
import {MainPages} from "../../constants/routes/mainPages.ts";

import "./home.scss";

export const Home = () => {
    const navigate = useNavigate();

    const tiles = [
        {
            title: "Manage Cohorts",
            description: "View all cohorts",
            action: () => navigate(MainRoutes[MainPages.Cohorts])
        },
        {
            title: "Waitlist Management",
            description: "Add, Queue or Dequeue Creators from your waitlist for your existing cohorts",
            action: () => navigate(MainRoutes[MainPages.Waitlist])
        },
    ]
    return (
        <PageWrapper>
            <div className="home">
                <TextBlock
                    headline={"Welcome to Creator Manager!"}
                    description={"You can manage your cohorts and waitlists here."}/>

                {/* Main Options*/}
                <Grid tiles={tiles}/>
            </div>
        </PageWrapper>
    )
}
