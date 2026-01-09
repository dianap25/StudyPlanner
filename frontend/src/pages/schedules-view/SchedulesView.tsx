import { useEffect, useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import type { ISchedule } from './ScheduleItem';
import { ScheduleService } from '../../services/ScheduleService';
import ScheduleItem from './ScheduleItem';
import type { AxiosError } from 'axios';
import FilterDropdown from './FilterDropdown';

export default function SchedulesView() {
  const [schedules, setSchedules] = useState<ISchedule[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [filter, setFilter] = useState<string>('All');
  const [orderAsc, setOrderAsc] = useState<boolean>(true);
  const navigate = useNavigate();

  const fetchSchedules = async () => {
    setLoading(true);
    setError('');

    try {
      const data = await ScheduleService.getSchedules();
      setSchedules(data);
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
    fetchSchedules();
  }, []);

  const availableSemesters = useMemo(() => {
    const semesters = schedules.map((s) => s.semesterNumber.toString());
    const semesterArray = Array.from(new Set(semesters)).sort((a, b) => Number(a) - Number(b));
    return ['All', ...semesterArray];
  }, [schedules]);

  const filteredSchedules = useMemo(() => {
    let filtered = schedules;

    if (filter !== 'All') {
      filtered = schedules.filter((s) => s.semesterNumber === Number(filter));
    }

    filtered = filtered
      .slice()
      .sort((a, b) =>
        orderAsc
          ? a.dateCreated.localeCompare(b.dateCreated)
          : b.dateCreated.localeCompare(a.dateCreated),
      );

    return filtered;
  }, [schedules, filter, orderAsc]);

  return (
    <div className="container p-3">
      <div className="card shadow-sm">
        <div className="card-header bg-light d-flex justify-content-between align-items-center flex-wrap gap-3">
          <h5 className="mb-0 text-dark">My Schedules</h5>

          <div className="d-flex align-items-center gap-2 flex-wrap">
            <button
              className="btn btn-primary"
              onClick={() => navigate('/schedules/create')}
              title="Create a new schedule"
            >
              <i className="bi bi-plus-lg me-2"></i>Create New
            </button>

            <FilterDropdown
              filter={filter}
              orderAsc={orderAsc}
              setFilter={setFilter}
              setOrderAsc={setOrderAsc}
              availableSemesters={availableSemesters}
            />
          </div>
        </div>

        <div className="card-body">
          {loading ? (
            <div
              className="d-flex justify-content-center align-items-center"
              style={{ minHeight: 140 }}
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
            <div className="list-group list-group-flush gap-2">
              {filteredSchedules.map((schedule: ISchedule) => (
                <ScheduleItem key={schedule.id} {...schedule} refresh={fetchSchedules} />
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
