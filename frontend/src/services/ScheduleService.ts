import api from "../api";
import type { ScheduleInput } from "../pages/schedules-view/NewScheduleForm";
import type { ISchedule } from "../pages/schedules-view/ScheduleItem";

async function getSchedules(): Promise<ISchedule[] | null> {
  try {
    const res = await api.get("/schedules");
    return res.data as ISchedule[];
  } catch (error: any) {
    const message =
      error.response?.data?.message || error.message || "Unknown error";
    throw new Error(message);
  }
}

async function copySchedule(id: number) {
  try {
    return api.post(`/schedules/${id}/copy`);
  } catch (error: any) {
    const message =
      error.response?.data?.message || error.message || "Unknown error";
    throw new Error(message);
  }
}

async function deleteSchedule(id: number) {
  try {
    return api.delete(`/schedules/${id}`);
  } catch (error: any) {
    const message =
      error.response?.data?.message || error.message || "Unknown error";
    throw new Error(message);
  }
}

async function createSchedule(schedule: ScheduleInput) {
  try {
    return api.post(`/schedules`, schedule);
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
};
