import {Cohort} from "./cohort";

export interface WaitingList {
    id: string;
    capacity: number;
    entries: Cohort[];
    createdAt: Date;
    name: string;
    updatedAt: Date;
}

export interface WaitinglistDto {
    creatorsWaiting: number;
    waitlist: WaitingList;
}