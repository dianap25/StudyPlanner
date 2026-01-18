import api from '../api';
import type { AxiosError } from 'axios';
import type { ScheduleInput } from '../pages/schedules-view/NewScheduleForm';
import type { ISchedule } from '../pages/schedules-view/ScheduleItem';
import type { IScheduleDetails } from '../pages/schedule-detail/ScheduleDetails';
import type { IProgrammeClassSummaryDto } from '../pages/schedule-detail/SummaryTable';

export function extractErrorMessage(error: unknown): string {
  if (typeof error === 'object' && error !== null && 'response' in error) {
    const axiosErr = error as AxiosError<{ message?: string }>;
    return axiosErr.response?.data?.message || axiosErr.message || 'Unknown error';
  }

  if (error instanceof Error) {
    return error.message;
  }

  return 'Unknown error';
}

async function getSchedules(): Promise<ISchedule[]> {
  try {
    const res = await api.get('/schedules');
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

async function getScheduleById(id: number | string | undefined): Promise<IScheduleDetails> {
  try {
    const res = await api.get(`/schedules/${id}`);
    return res.data as IScheduleDetails;
  } catch (error: unknown) {
    throw new Error(extractErrorMessage(error));
  }
}

async function addCourseToSchedule(id: number | string, courseId: string) {
  try {
    const res = await api.post(`/schedules/${id}/courses/${courseId}`);
    return res;
  } catch (error: unknown) {
    throw new Error(extractErrorMessage(error));
  }
}

async function removeCourseFromSchedule(id: number | string, courseId: string) {
  try {
    const res = await api.delete(`/schedules/${id}/courses/${courseId}`);
    return res;
  } catch (error: unknown) {
    throw new Error(extractErrorMessage(error));
  }
}

async function getScheduleSummary(
  id: number | string | undefined,
): Promise<IProgrammeClassSummaryDto> {
  try {
    const res = await api.get(`/schedules/${id}/summary-check`);
    return res.data as IProgrammeClassSummaryDto;
  } catch (error: unknown) {
    throw new Error(extractErrorMessage(error));
  }
}

export const ScheduleService = {
  getSchedules,
  copySchedule,
  deleteSchedule,
  createSchedule,
  getScheduleById,
  addCourseToSchedule,
  removeCourseFromSchedule,
  getScheduleSummary,
};
