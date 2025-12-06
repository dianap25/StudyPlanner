import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { type ISchedule } from '../schedules-view/ScheduleItem';
import { ScheduleService } from '../../services/ScheduleService';
import type { AxiosError } from 'axios';
import type { ICourse } from '../courses-view/CoursesView';

export interface IScheduleCourse extends ICourse {}

export interface IScheduleDetails extends ISchedule {
  courses: IScheduleCourse[];
}

export default function ScheduleDetails() {
  const { id } = useParams();
  const [schedule, setSchedule] = useState<IScheduleDetails | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const fetchSchedule = async () => {
    setLoading(true);
    setError('');

    try {
      const data = await ScheduleService.getScheduleById(id);
      setSchedule(data);
    } catch (err: unknown) {
      if (typeof err === 'object' && err !== null && 'response' in err) {
        const axiosErr = err as AxiosError<{ error?: string }>;
        setError(axiosErr.response?.data?.error || axiosErr.message || 'Failed to load schedules');
      } else if (err instanceof Error) {
        setError(err.message);
      } else {
        setError('Failed to load schedules');
      }
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchSchedule();
  }, [id]);

  const handleRemoveCourse = async (courseId: string) => {
    if (id) await ScheduleService.removeCourseFromSchedule(id, courseId);
    setSchedule((prev) =>
      prev ? { ...prev, courses: prev.courses.filter((c) => c.id !== courseId) } : prev,
    );
  };

  return (
    <div className="container p-3">
      <div className="card shadow">
        <div className="card-header text-left">
          <h2 className="mb-1">{schedule?.name ?? 'Schedule'}</h2>
          <h4 className="text-muted">Semester: {schedule?.semesterNumber ?? '-'}</h4>
          <h5 className="text-muted">
            Created: {schedule ? new Date(schedule.dateCreated).toLocaleString() : '-'}
          </h5>
        </div>

        <div className="card-body">
          {loading ? (
            <div
              className="d-flex justify-content-center align-items-center"
              style={{ minHeight: 160 }}
            >
              <div className="spinner-border" role="status">
                <span className="visually-hidden">Loading...</span>
              </div>
            </div>
          ) : error ? (
            <div className="alert alert-danger text-center mb-0">{error}</div>
          ) : (
            <>
              <div className="d-flex justify-content-center gap-2 mb-3">
                <button className="btn btn-primary">Define Course Groups</button>
                <button className="btn btn-primary">Define Requirements</button>
              </div>

              <div className="mb-4">
                <div className="d-flex gap-3 align-items-center mb-2">
                  <h4 className="text-muted">Courses</h4>
                  <Link to={`/schedules/${id}/courses`} className="btn btn-outline-primary btn-sm">
                    <i className="bi bi-plus-lg fs-4"></i>
                  </Link>
                </div>
                <div className="border rounded p-3">
                  {schedule?.courses.map((course) => (
                    <div className="mb-3">
                      <p key={course.id}>{course.name}</p>
                      <button
                        onClick={() => handleRemoveCourse(course.id)}
                        className="btn btn-primary"
                      >
                        Remove
                      </button>
                    </div>
                  ))}
                </div>
              </div>

              <div>
                <h4 className="text-muted">Summary</h4>
                <div className="border rounded p-3">{}</div>
              </div>
            </>
          )}
        </div>
      </div>
    </div>
  );
}
