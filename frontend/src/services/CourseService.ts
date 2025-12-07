import api from '../api';
import type { ICourseItem } from '../pages/courses-view/CoursesView';
import { extractErrorMessage } from './ScheduleService';

async function getCourses(scheduleId?: number | string): Promise<ICourseItem[]> {
  try {
    const res = await api.get('/courses', { params: { scheduleId } });
    return res.data as ICourseItem[];
  } catch (error: unknown) {
    throw new Error(extractErrorMessage(error));
  }
}

export const CourseService = {
  getCourses,
};
