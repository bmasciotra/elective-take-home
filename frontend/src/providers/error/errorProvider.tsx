import {createContext, useCallback, useContext, useState, type ReactNode} from "react";
import "./errorProvider.scss";

interface ErrorToast {
    id: number;
    message: string;
}

interface ErrorContextValue {
    showError: (message: string) => void;
}

const ErrorContext = createContext<ErrorContextValue | null>(null);

export const useError = (): ErrorContextValue => {
    const context = useContext(ErrorContext);

    if (!context) throw new Error("useError must be used within an ErrorProvider");

    return context;
};

// Auto-dismiss each toast after this long
const VISIBLE_MS = 5000;

export const ErrorProvider: React.FC<{ children: ReactNode }> = ({children}) => {

    const [toasts, setToasts] = useState<ErrorToast[]>([]);

    const dismiss = useCallback((id: number) => {
        setToasts(prev => prev.filter(t => t.id !== id));
    }, []);

    const showError = useCallback((message: string) => {
        const id = Date.now() + Math.random();

        setToasts(prev => [...prev, {id, message}]);

        setTimeout(() => dismiss(id), VISIBLE_MS);
    }, [dismiss]);

    return (
        <ErrorContext.Provider value={{showError}}>
            {children}
            <div className="error-toasts" role="alert" aria-live="assertive">
                {toasts.map(toast => (
                    <div key={toast.id} className="error-toast" onClick={() => dismiss(toast.id)}>
                        <span className="error-toast__message">{toast.message}</span>
                        <button className="error-toast__close" aria-label="Dismiss">×</button>
                    </div>
                ))}
            </div>
        </ErrorContext.Provider>
    )
}
