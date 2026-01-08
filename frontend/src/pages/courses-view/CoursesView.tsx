import { useEffect, useState } from 'react';
import { CourseService } from '../../services/CourseService';
import type { AxiosError } from 'axios';
import SearchBar from './SearchBar';
import CourseItem from './CourseItem';
import { defaultFilter, type SearchFilters } from './SearchUtils';

export interface ICourse {
  id: string;
  name: string;
  ects: number;
  faculty: string;
  terms: string[];
}

export interface ICourseItem extends ICourse {
  isAdded: boolean;
}

interface CourseViewProps {
  scheduleId?: string;
}

export default function CoursesView({ scheduleId }: CourseViewProps) {
  const [courses, setCourses] = useState<ICourseItem[]>([]);
  const [filters, setFilters] = useState<SearchFilters>(() => ({
    ...defaultFilter,
    scheduleId: scheduleId ? Number(scheduleId) : undefined,
  }));
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    setFilters((prev) => ({
      ...prev,
      scheduleId: scheduleId ? Number(scheduleId) : undefined,
    }));
  }, [scheduleId]);

  const fetchCourses = async (activeFilters: SearchFilters) => {
    setLoading(true);
    setError('');

    try {
      const result = await CourseService.getCoursesFiltered(activeFilters);
      setCourses(result);
    } catch (err: unknown) {
      if (typeof err === 'object' && err !== null && 'response' in err) {
        const axiosErr = err as AxiosError<{ error?: string }>;
        setError(axiosErr.response?.data?.error || axiosErr.message || 'Failed to load courses');
      } else if (err instanceof Error) {
        setError(err.message);
      } else {
        setError('Failed to load courses');
      }
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchCourses(filters);
  }, [filters]);

  const updateCourses = (courseId: string, isAdded: boolean) => {
    setCourses((prev) => prev.map((c) => (c.id === courseId ? { ...c, isAdded } : c)));
  };

  const filteredCourses = filters.courseName
    ? courses.filter((c) => c.name.toLowerCase().includes(filters.courseName!.toLowerCase()))
    : courses;

  return (
    <div className="container p-3">
      <SearchBar scheduleId={scheduleId ? Number(scheduleId) : undefined} onSearch={setFilters} />
      <div className="card shadow-sm">
        <div className="card-header bg-light d-flex justify-content-between align-items-center">
          <h5 className="mb-0 text-dark">Available Courses</h5>
        </div>

        <div className="card-body">
          {loading ? (
            <div
              className="d-flex justify-content-center align-items-center"
              style={{ minHeight: 200 }}
            >
              <div className="spinner-border text-primary" role="status">
                <span className="visually-hidden">Loading...</span>
              </div>
            </div>
          ) : error ? (
            <div className="alert alert-danger mb-0" role="alert">
              {error}
            </div>
          ) : (
            <div className="table-responsive">
              <table className="table table-hover table-striped mb-0">
                <thead className="table-light">
                  <tr>
                    <th className="text-dark">ID</th>
                    <th className="text-dark">Name</th>
                    <th className="text-dark">Faculty</th>
                    <th className="text-dark">Terms</th>
                    <th className="text-dark">ECTS</th>
                    <th className="text-end text-dark">Actions</th>
                  </tr>
                </thead>
                <tbody>
                  {filteredCourses.map((course) => (
                    <CourseItem
                      key={course.id}
                      {...course}
                      scheduleId={scheduleId}
                      onUpdate={updateCourses}
                    />
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
