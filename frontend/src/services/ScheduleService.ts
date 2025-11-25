import api from "../api";
import type { ScheduleInput } from "../pages/schedules-view/NewScheduleForm";
import type { ISchedule } from "../pages/schedules-view/ScheduleItem";

async function getSchedules(): Promise<ISchedule[]> {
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
    const res = await api.post(`/schedules/${id}/copy`);
    return res;
  } catch (error: any) {
    const message =
      error.response?.data?.message || error.message || "Unknown error";
    throw new Error(message);
  }
}

async function deleteSchedule(id: number) {
  try {
    const res = await api.delete(`/schedules/${id}`);
    return res;
  } catch (error: any) {
    const message =
      error.response?.data?.message || error.message || "Unknown error";
    throw new Error(message);
  }
}

async function createSchedule(schedule: ScheduleInput) {
  try {
    const res = await api.post(`/schedules`, schedule);
    return res;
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
