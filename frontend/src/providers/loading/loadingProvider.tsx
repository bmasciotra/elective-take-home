import {createContext, useCallback, useContext, useRef, useState, type ReactNode} from "react";
import "./loadingProvider.scss";

interface LoadingContextValue {
    isLoading: boolean;
    startLoading: () => void;
    stopLoading: () => void;
}

const LoadingContext = createContext<LoadingContextValue | null>(null);

export const useLoading = (): LoadingContextValue => {
    const context = useContext(LoadingContext);

    if (!context) throw new Error("useLoading must be used within a LoadingProvider");

    return context;
};

// Keep the bar visible at least this long so fast loads don't flicker
const MIN_VISIBLE_MS = 500;

export const LoadingProvider: React.FC<{ children: ReactNode }> = ({children}) => {

    const [isLoading, setIsLoading] = useState(false);

    // Count concurrent requests so the bar only hides once everything settles
    const pending = useRef(0);
    const startedAt = useRef(0);

    const startLoading = useCallback(() => {
        if (pending.current === 0) startedAt.current = Date.now();

        pending.current += 1;

        setIsLoading(true);
    }, []);

    const stopLoading = useCallback(() => {
        pending.current = Math.max(0, pending.current - 1);

        if (pending.current > 0) return;

        // Delay hiding until the minimum visible window has elapsed
        const remaining = Math.max(0, MIN_VISIBLE_MS - (Date.now() - startedAt.current));

        setTimeout(() => {
            if (pending.current === 0) setIsLoading(false);
        }, remaining);
    }, []);

    return (
        <LoadingContext.Provider value={{isLoading, startLoading, stopLoading}}>
            {isLoading && <div className="global-loader" role="progressbar" aria-busy="true"/>}
            {children}
        </LoadingContext.Provider>
    )
}
