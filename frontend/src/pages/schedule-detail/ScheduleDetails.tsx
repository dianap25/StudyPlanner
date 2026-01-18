import { Link, useParams, useNavigate } from 'react-router-dom';
import { type ISchedule } from '../schedules-view/ScheduleItem';
import type { ICourse } from '../courses-view/CoursesView';
import ScheduleCourseItem from './ScheduleCourseItem';
import { useSchedule } from '../../hooks/useSchedule';
import { NoteService, type NoteType } from '../../services/NoteService';
import SummaryTable from './SummaryTable';

export interface IScheduleCourse extends ICourse {
  note?: string;
  noteType?: string;
  programmeClassName?: string;
}

export interface IScheduleDetails extends ISchedule {
  courses: IScheduleCourse[];
}

export default function ScheduleDetails() {
  const { id } = useParams();
  const navigate = useNavigate();
  const { schedule, loading, error, removeCourse } = useSchedule(id);
  const saveNote = async (courseId: string, payload: { type: NoteType; value: string }) => {
    if (!id) throw new Error('Schedule id is missing');
    await NoteService.upsertCourseNote(Number(id), courseId, payload);
  };

  const deleteNote = async (courseId: string) => {
    if (!id) throw new Error('Schedule id is missing');
    await NoteService.deleteCourseNote(Number(id), courseId);
  };

  return (
    <div className="container p-3">
      <div className="card shadow-sm">
        <div className="card-header bg-light text-left">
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
                <button
                  className="btn btn-primary"
                  onClick={() => navigate(`/schedules/${id}/classes`)}
                >
                  Define Course Groups
                </button>
                <button className="btn btn-primary" onClick={() => navigate(`/requirements/${id}`)}>
                  Define Requirements
                </button>
              </div>

              <div className="mb-4">
                <div className="d-flex gap-3 align-items-center mb-2">
                  <h4 className="text-muted">Courses</h4>
                  <Link to={`/schedules/${id}/courses`} className="btn btn-outline-primary btn-sm">
                    <i className="bi bi-plus-lg fs-4"></i>
                  </Link>
                </div>
                <div className="border shadow-sm rounded p-3">
                  {schedule?.courses.map((course) => (
                    <ScheduleCourseItem
                      key={course.id}
                      {...course}
                      scheduleId={Number(id)}
                      onUpdate={removeCourse}
                      onSaveNote={saveNote}
                      onDeleteNote={deleteNote}
                    />
                  ))}
                </div>
              </div>

              <div>
                <h4 className="text-muted">Summary</h4>
                <div className="border rounded p-3">
                  <SummaryTable
                    scheduleId={id!}
                    courses={schedule?.courses ?? []}
                    loading={loading}
                  />
                </div>
              </div>
            </>
          )}
        </div>
      </div>
    </div>
  );
}
