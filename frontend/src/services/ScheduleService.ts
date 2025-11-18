import api from "../api";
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

export const ScheduleService = {
  getSchedules,
};
