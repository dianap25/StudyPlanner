import type { ICourseItem } from './CoursesView';

export interface SearchFilters {
  scheduleId?: number;
  courseName?: string;
  faculty?: string;
  term?: string;
  ects?: number;
}

export interface ISearchDto extends SearchFilters {
  page: number;
  pageSize: number;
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

    if (!filters.term) return true;
    switch (filters.term) {
      case 'Summer':
        return course.terms.includes('Summer');
      case 'Winter':
        return course.terms.includes('Winter');
      case 'All Year':
        return course.terms.includes('Summer') && course.terms.includes('Winter');
      default:
        return true;
    }
  });
}
