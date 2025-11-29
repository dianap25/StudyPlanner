import api from "../api";
import type { AxiosError } from "axios";
import type { ScheduleInput } from "../pages/schedules-view/NewScheduleForm";
import type { ISchedule } from "../pages/schedules-view/ScheduleItem";

function extractErrorMessage(error: unknown): string {
  if (typeof error === "object" && error !== null && "response" in error) {
    const axiosErr = error as AxiosError<{ message?: string }>;
    return (
      axiosErr.response?.data?.message ||
      axiosErr.message ||
      "Unknown error"
    );
  }

  if (error instanceof Error) {
    return error.message;
  }

  return "Unknown error";
}

async function getSchedules(): Promise<ISchedule[]> {
  try {
    const res = await api.get("/schedules");
    return res.data as ISchedule[];
  } catch (error: unknown) {
    throw new Error(extractErrorMessage(error));
  }
}

async function copySchedule(id: number) {
  try {
    const res = await api.post(`/schedules/${id}/copy`);
    return res;
  } catch (error: unknown) {
    throw new Error(extractErrorMessage(error));
  }
}

async function deleteSchedule(id: number) {
  try {
    const res = await api.delete(`/schedules/${id}`);
    return res;
  } catch (error: unknown) {
    throw new Error(extractErrorMessage(error));
  }
}

async function createSchedule(schedule: ScheduleInput) {
  try {
    const res = await api.post(`/schedules`, schedule);
    return res;
  } catch (error: unknown) {
    throw new Error(extractErrorMessage(error));
  }
}

async function getScheduleById(
  id: number | string | undefined
): Promise<ISchedule> {
  try {
    const res = await api.get(`/schedules/${id}`);
    return res.data as ISchedule;
  } catch (error: any) {
    const message =
      error.response?.data?.message || error.message || "Unknown error";
    throw new Error(message);
  }
}

async function getScheduleById(
  id: number | string | undefined
): Promise<ISchedule> {
  try {
    const res = await api.get(`/schedules/${id}`);
    return res.data as ISchedule;
  } catch (error: any) {
    const message =
      error.response?.data?.message || error.message || "Unknown error";
    throw new Error(message);
  }
}

export const ScheduleService = {
  getSchedules,
  copySchedule,
  deleteSchedule,
  createSchedule,
  getScheduleById,
};
