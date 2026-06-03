export interface Cohort {
    id: string;
    order: number;
    numberOfCreators: number;
}

export interface CohortDto {
    cohort: Cohort;
    waitlistId: string;
}