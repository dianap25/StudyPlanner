import { useCallback, useEffect, useState } from 'react';
import { CourseService } from '../../services/CourseService';
import type { AxiosError } from 'axios';
import SearchBar from './SearchBar';
import CourseItem from './CourseItem';
import { defaultFilter, type ISearchDto, type SearchFilters } from './SearchUtils';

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
  const [page, setPage] = useState(1);
  const pageSize = 20;
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    setFilters((prev) => ({
      ...prev,
      scheduleId: scheduleId ? Number(scheduleId) : undefined,
    }));
  }, [scheduleId]);

  const fetchCourses = useCallback(
    async (activeFilters: ISearchDto) => {
      setLoading(true);
      setError('');

      try {
        const result = await CourseService.getCoursesFiltered({
          ...activeFilters,
          page,
          pageSize,
        });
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
    },
    [page, pageSize],
  );

  useEffect(() => {
    fetchCourses({
      ...filters,
      page,
      pageSize,
    });
  }, [filters, page, fetchCourses]);

  const updateCourses = (courseId: string, isAdded: boolean) => {
    setCourses((prev) => prev.map((c) => (c.id === courseId ? { ...c, isAdded } : c)));
  };

  return (
    <div className="container p-3">
      <SearchBar
        scheduleId={scheduleId ? Number(scheduleId) : undefined}
        onSearch={(newFilters) => {
          setFilters(newFilters);
          setPage(1);
        }}
      />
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
                  {courses.map((course) => (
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
          <div className="d-flex justify-content-center gap-5 align-items-center mt-3">
            <button
              className="btn btn-outline-primary"
              onClick={() => setPage((prev) => Math.max(prev - 1, 1))}
              disabled={page === 1}
            >
              Prev
            </button>

            <span>Page {page}</span>

            <button
              className="btn btn-outline-primary"
              onClick={() => setPage((prev) => prev + 1)}
              disabled={courses.length < pageSize} // ostatnia strona
            >
              Next
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
