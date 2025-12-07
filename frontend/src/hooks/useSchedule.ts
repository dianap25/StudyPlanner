import { useEffect, useState } from 'react';
import type { AxiosError } from 'axios';
import { ScheduleService } from '../services/ScheduleService';
import type { IScheduleDetails } from '../pages/schedule-detail/ScheduleDetails';

export function useSchedule(id?: string) {
  const [schedule, setSchedule] = useState<IScheduleDetails | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const fetchSchedule = async () => {
    if (!id) return;

    setLoading(true);
    setError('');

    try {
      const data = await ScheduleService.getScheduleById(id);
      setSchedule(data);
    } catch (err: unknown) {
      if (typeof err === 'object' && err !== null && 'response' in err) {
        const axiosErr = err as AxiosError<{ error?: string }>;
        setError(axiosErr.response?.data?.error || axiosErr.message || 'Failed to load schedule');
      } else if (err instanceof Error) {
        setError(err.message);
      } else {
        setError('Failed to load schedule');
      }
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchSchedule();
  }, [id]);

  const refresh = () => {
    fetchSchedule();
  };

  const removeCourse = async (courseId: string) => {
    if (!id) return;
    await ScheduleService.removeCourseFromSchedule(id, courseId);
    refresh();
  };

  return {
    schedule,
    loading,
    error,
    refresh,
    removeCourse,
  };
}
