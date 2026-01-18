import type { IScheduleCourse } from './ScheduleDetails';
import { ScheduleService } from '../../services/ScheduleService';
import type { AxiosError } from 'axios';
import { Fragment, useState } from 'react';

export interface IProgrammeClassSummaryDto {
  programmeClassId: number;
  programmeClassName: string;
  requiredEcts: number;
  sumEcts: number;
  isRequirementMet: boolean;
}

interface Props {
  courses: IScheduleCourse[];
  scheduleId: string;
  loading?: boolean;
}

export default function SummaryTable({ courses, scheduleId, loading: parentLoading }: Props) {
  const [showSummary, setShowSummary] = useState(false);
  const [summary, setSummary] = useState<IProgrammeClassSummaryDto[]>([]);
  const [loadingSummary, setLoadingSummary] = useState(false);
  const [error, setError] = useState('');

  const fetchSummary = async () => {
    setLoadingSummary(true);
    setError('');

    try {
      const data = await ScheduleService.getScheduleSummary(scheduleId);
      setSummary(data);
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
      setLoadingSummary(false);
    }
  };

  const handleToggleSummary = () => {
    if (!showSummary) {
      fetchSummary();
    } else {
      fetchSummary();
    }
    setShowSummary(!showSummary);
  };

  const groupedCourses = courses.reduce<Record<string, IScheduleCourse[]>>((acc, course) => {
    const key = course.programmeClassName || 'No Class';
    if (!acc[key]) acc[key] = [];
    acc[key].push(course);
    return acc;
  }, {});

  return (
    <div>
      {parentLoading ? (
        <div
          className="d-flex justify-content-center align-items-center"
          style={{ minHeight: 160 }}
        >
          <div className="spinner-border" role="status">
            <span className="visually-hidden">Loading courses...</span>
          </div>
        </div>
      ) : (
        <table className="table table-bordered">
          <thead className="table-light">
            <tr>
              <th style={{ width: '30%' }}>Course ID</th>
              <th style={{ width: '50%' }}>Name</th>
              <th style={{ width: '20%' }}>ECTS</th>
            </tr>
          </thead>

          <tbody>
            {Object.entries(groupedCourses).map(([programmeClass, classCourses]) => (
              <Fragment key={programmeClass}>
                <tr className="table-secondary">
                  <td colSpan={3} className="fw-bold">
                    {programmeClass}
                  </td>
                </tr>

                {classCourses.map((course) => (
                  <tr key={course.id}>
                    <td>{course.id}</td>
                    <td>{course.name}</td>
                    <td>{course.ects}</td>
                  </tr>
                ))}
              </Fragment>
            ))}
          </tbody>
        </table>
      )}

      <div className="mb-3">
        <button className="btn btn-primary" onClick={handleToggleSummary}>
          {showSummary ? 'Refresh Summary' : 'Show Summary'}
        </button>
      </div>

      {showSummary && (
        <>
          {loadingSummary ? (
            <div>Loading summary...</div>
          ) : error ? (
            <div className="alert alert-danger">{error}</div>
          ) : summary.length === 0 ? (
            <div>No summary data available</div>
          ) : (
            <table className="table table-bordered">
              <thead>
                <tr>
                  <th>Programme Class</th>
                  <th>Required ECTS</th>
                  <th>Earned ECTS</th>
                  <th>Requirement Met</th>
                </tr>
              </thead>
              <tbody>
                {summary.map((s) => (
                  <tr
                    key={s.programmeClassId}
                    className={s.isRequirementMet ? 'table-success' : 'table-danger'}
                  >
                    <td>{s.programmeClassName}</td>
                    <td>{s.requiredEcts}</td>
                    <td>{s.sumEcts}</td>
                    <td>
                      {s.isRequirementMet ? (
                        <i className="bi bi-check-circle-fill text-success"></i>
                      ) : (
                        <i className="bi bi-x-circle-fill text-danger"></i>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </>
      )}
    </div>
  );
}
