import api from '../api';
import type { ICourse } from '../pages/courses-view/CoursesView';
import { extractErrorMessage } from './ScheduleService';

async function getCourses(): Promise<ICourse[]> {
  try {
    const res = await api.get('/courses');
    return res.data as ICourse[];
  } catch (error: unknown) {
    throw new Error(extractErrorMessage(error));
  }
}

export const CourseService = {
  getCourses,
};
