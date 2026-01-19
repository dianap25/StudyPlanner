import api from '../api';
import type { ICourseItem } from '../pages/courses-view/CoursesView';
import { extractErrorMessage } from './ScheduleService';
import type { ISearchDto, SearchFilters } from '../pages/courses-view/SearchUtils';

async function getCourses(scheduleId?: number | string): Promise<ICourseItem[]> {
  try {
    const res = await api.get('/courses', { params: { scheduleId } });
    return res.data as ICourseItem[];
  } catch (error: unknown) {
    throw new Error(extractErrorMessage(error));
  }
}

function toFilteredQuery(filters: ISearchDto) {
  const params: Record<string, string | number> = {};
  if (filters.scheduleId) params.scheduleId = filters.scheduleId;
  if (filters.courseName) params.CourseName = filters.courseName;
  if (filters.faculty) params.FacultyId = filters.faculty;
  if (filters.term) params.Term = filters.term;
  if (filters.ects !== undefined) params.Ects = filters.ects;
  if (filters.page) params.Page = filters.page;
  if (filters.pageSize) params.PageSize = filters.pageSize;

  return params;
}

async function getCoursesFiltered(filters: ISearchDto): Promise<ICourseItem[]> {
  try {
    const res = await api.get('/courses/filtered', {
      params: toFilteredQuery(filters),
    });
    return res.data as ICourseItem[];
  } catch (error: unknown) {
    throw new Error(extractErrorMessage(error));
  }
}

export const CourseService = {
  getCourses,
  getCoursesFiltered,
};
