import type { ICourse, ICourseItem } from './CoursesView';

export interface SearchFilters {
  courseName?: string;
  faculty?: string;
  term?: string;
  ects?: number | undefined;
}

export const defaultFilter: SearchFilters = {
  courseName: '',
  faculty: '',
  term: '',
  ects: undefined,
};

export function filterCourses(courses: ICourseItem[], filters: SearchFilters) {
  return courses.filter((course) => {
    if (filters.courseName) {
      if (!course.name.toLowerCase().includes(filters.courseName.toLowerCase())) return false;
    }

    if (filters.faculty) {
      if (!course.faculty.toLowerCase().includes(filters.faculty.toLowerCase())) return false;
    }

    if (filters.ects !== undefined && course.ects < filters.ects) return false;

    if (filters.term) {
      if (filters.term == 'Summer') {
        if (!course.terms.includes('Summer')) return false;
      }
      if (filters.term == 'Winter') {
        if (!course.terms.includes('Winter')) return false;
      }
      if (filters.term == 'All year') {
        if (!course.terms.includes('Summer') || !course.terms.includes('Winter')) {
          return false;
        }
      }
    }

    return true;
  });
}
