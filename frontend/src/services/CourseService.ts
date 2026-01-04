import api from "../api";
import type { ICourseItem } from "../pages/courses-view/CoursesView";
import { extractErrorMessage } from "./ScheduleService";
import type { SearchFilters } from "../pages/courses-view/SearchUtils";

async function getCourses(scheduleId?: number | string): Promise<ICourseItem[]> {
  try {
    const res = await api.get("/courses", { params: { scheduleId } });
    return res.data as ICourseItem[];
  } catch (error: unknown) {
    throw new Error(extractErrorMessage(error));
  }
}

function toFilteredQuery(filters: SearchFilters) {
  const params: Record<string, string | number> = {};
  if (filters.scheduleId) params.scheduleId = filters.scheduleId;
  if (filters.faculty) params.FacultyId = filters.faculty;
  if (filters.term) params.Term = filters.term;
  if (filters.ects !== undefined) params.Ects = filters.ects;

  return params;
}

async function getCoursesFiltered(filters: SearchFilters): Promise<ICourseItem[]> {
  try {
    const res = await api.get("/courses/filtered", {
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
