import {MainPages} from "./mainPages.ts";

export const MainRoutes: Record<MainPages, string> = {
    [MainPages.Home]: "/",
    [MainPages.Cohorts]: "/cohorts",
    [MainPages.Waitlist]: "/waitlist",
}