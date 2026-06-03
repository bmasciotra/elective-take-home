import {type ReactNode, useEffect} from "react";
import "./dialog.scss";

export interface DialogProps {
    open: boolean;
    title?: string;
    onClose: () => void;
    children: ReactNode;
}

export const Dialog: React.FC<DialogProps> = ({open, title, onClose, children}) => {

    // Close the dialog when the Escape key is pressed
    useEffect(() => {
        const onKey = (e: KeyboardEvent) => e.key === "Escape" && onClose();

        // Remove on keydown
        if (open) document.addEventListener("keydown", onKey);

        return () => document.removeEventListener("keydown", onKey);
    }, [open, onClose]);

    if (!open) return null;

    return (
        <div className="dialog" onClick={onClose}>
            <div className="dialog__container" onClick={(e) => e.stopPropagation()}>
                <div className="dialog__header">
                    {title && <h2>{title}</h2>}
                    <button
                        className="dialog__close"
                        onClick={onClose}
                        aria-label="Close">
                        ×
                    </button>
                </div>
                <div className="dialog__body">
                    {children}
                </div>
            </div>
        </div>
    )
}
