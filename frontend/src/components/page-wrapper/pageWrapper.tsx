import {Navigation} from "../navigation/navigation.tsx";
import { type ReactNode} from 'react';
import "./page-wrapper.scss";

export interface PageWrapperProps {
    children: ReactNode
}

export const PageWrapper: React.FC<PageWrapperProps> = ({children}) => {
    return (
        <div className={"page-wrapper"}>
            <Navigation/>
            {/* Child page content*/}
            {children}
        </div>

    )
}