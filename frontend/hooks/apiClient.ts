import axios from "axios"
import { useEffect } from "react"
import { WaitingList, WaitinglistDto } from "../data-access/interfaces/waitingList.ts";
import { CohortDto } from "../data-access/interfaces/cohort.ts";
import { useError } from "../src/providers/error/errorProvider.tsx";

// If testing locally set baseURL to "http://localhost:5188" with backend running
const api = axios.create({ baseURL: "https://pr-66b46fa1c3234d719f0d47b4227d73a4.ecs.us-west-2.on.aws" });

const errorHandlerRef: { current: (message: string) => void } = { current: () => { } };

// Error handling/State Management
api.interceptors.response.use(
    response => response,
    error => {
        errorHandlerRef.current(error.response?.data?.message ?? "Something went wrong. Please try again.");
        return Promise.reject(error);
    }
);

export const useApiClient = () => {

    const { showError } = useError();

    useEffect(() => {
        errorHandlerRef.current = showError;
    }, [showError]);

    // Waitlist API Calls
    const getAllWaitlist = async (): Promise<WaitinglistDto[]> => {
        return (await api.get(`/waitlist/GetAllWaitlists`)).data;
    }

    const createWaitlist = async (name: string, capacity: number, cohorts: number[]): Promise<WaitingList> => {
        return (await api.post(`/waitlist/Create`, {
            name,
            capacity,
            entries: cohorts.map((numberOfCreators, index) => ({
                order: index + 1,
                numberOfCreators,
            })),
        })).data;
    }

    const getWaitlistById = async (id: string): Promise<WaitingList> => {
        return (await api.get(`/waitlist/${id}`)).data;
    }

    const getAllCreatorsInWaitlist = async (): Promise<number> => {
        return (await api.get(`/waitlist/GetTotalOfCreatorsWaiting`)).data;
    }

    const addCreatorsToWaitlist = async (waitlistId: string, numberOfCreators: number): Promise<WaitinglistDto> => {
        return (await api.post(`/waitlist/AddCreatorsToWaitlist`, {
            waitlistId,
            numberOfCreators
        })).data;
    }

    const dequeueCreators = async (waitlistId: string, numberOfCreators: number): Promise<WaitinglistDto> => {
        return (await api.post(`/waitlist/DequeueCreators`, {
            waitlistId,
            numberOfCreators
        })).data;
    }

    const deleteWaitlist = async (waitlistId: string): Promise<void> => {
        await api.delete(`/waitlist/${waitlistId}`);
    }

    // Cohort API Calls
    const getAllCohorts = async (): Promise<CohortDto[]> => {
        return (await api.get(`/cohort/GetAllCohorts`)).data;
    }


    return {
        getAllWaitlist,
        getWaitlistById,
        getAllCohorts,
        getAllCreatorsInWaitlist,
        addCreatorsToWaitlist,
        dequeueCreators,
        deleteWaitlist,
        createWaitlist
    }
};
