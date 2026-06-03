import "./text-block.scss";

export interface TextBlockProps {
    headline: string;
    description?: string;
}

export const TextBlock: React.FC<TextBlockProps> = ({headline, description}) => {
    return (
        <div className="text-block">
            <div className={"text-block__container"}>
                <h1>{headline}</h1>
                <p>{description}</p>
            </div>
        </div>
    )
}