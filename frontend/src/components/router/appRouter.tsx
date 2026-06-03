import {BrowserRouter, Routes, Route} from 'react-router-dom'
import {Home} from "../../pages/home/home.tsx";
import {MainRoutes} from "../../constants/routes/mainRoutes.ts";
import {MainPages} from "../../constants/routes/mainPages.ts";
import {Cohorts} from "../../pages/cohorts/cohorts.tsx";
import {Waitlists} from "../../pages/waitlists/waitlists.tsx";

export const AppRouter = () => {

    return (
        <BrowserRouter>
            <Routes>
                <Route path={MainRoutes[MainPages.Home]} element={<Home/>}/>
                <Route path={MainRoutes[MainPages.Cohorts]} element={<Cohorts/>}/>
                <Route path={MainRoutes[MainPages.Waitlist]} element={<Waitlists/>}/>
            </Routes>
        </BrowserRouter>
    )
}