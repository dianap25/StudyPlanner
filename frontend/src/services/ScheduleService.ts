import api from '../api';
import type { AxiosError } from 'axios';
import type { ScheduleInput } from '../pages/schedules-view/NewScheduleForm';
import type { ISchedule } from '../pages/schedules-view/ScheduleItem';
import type { IScheduleDetails } from '../pages/schedule-detail/ScheduleDetails';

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

export const ScheduleService = {
  getSchedules,
  copySchedule,
  deleteSchedule,
  createSchedule,
  getScheduleById,
  addCourseToSchedule,
  removeCourseFromSchedule,
};

export type NoteType = "Normal" | "Warning";

export interface UpsertCourseNoteRequest {
  type: NoteType;
  value: string;
}

export interface UpsertCourseNoteResponse {
  noteId: number;
}

export interface NoteDto {
  id: number;
  type: NoteType;
  value: string;
}

export class NoteService {
  static async upsertCourseNote(
    scheduleId: number,
    courseId: string,
    payload: UpsertCourseNoteRequest
  ): Promise<UpsertCourseNoteResponse> {
    const res = await api.put<UpsertCourseNoteResponse>(
      `/schedules/${scheduleId}/courses/${courseId}/add-note`,
      payload
    );
    return res.data;
  }

  static async getOrCreateNote(
    scheduleId: number,
    courseId: string
  ): Promise<NoteDto> {
    const res = await api.get<NoteDto>(
      `/schedules/${scheduleId}/courses/${encodeURIComponent(courseId)}/note`
    );
    return res.data;
  }

  static async deleteCourseNote(scheduleId: number, courseId: string): Promise<void> {
    await api.delete(
      `/schedules/${scheduleId}/courses/${encodeURIComponent(courseId)}/note`
    );
  }
}



