import { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { type ISchedule } from '../schedules-view/ScheduleItem';
import { ScheduleService } from '../../services/ScheduleService';
import type { AxiosError } from 'axios';

export default function ScheduleDetails() {
  const { id } = useParams();
  const [schedule, setSchedule] = useState<ISchedule | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const navigate = useNavigate();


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

  return (
    <div className="container p-3">
      <div className="card">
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
                <button className="btn btn-primary" onClick={() => navigate(`/requirements/${id}`)}>Define Requirements</button>
              </div>

              <div className="mb-4">
                <h4 className="text-muted">Courses</h4>
                <div className="border rounded p-3">{}</div>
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
