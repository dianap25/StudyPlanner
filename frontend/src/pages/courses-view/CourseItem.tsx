import { ScheduleService } from '../../services/ScheduleService';
import type { ICourseItem } from './CoursesView';
import { getMissingDataReasons } from '../../utils/courseMissingData';

interface CourseItemProps extends ICourseItem {
  scheduleId?: string;
  onUpdate: (courseId: string, isAdded: boolean) => void;
}

export default function CourseItem(props: CourseItemProps) {
  const handleAddCourse = async () => {
    if (props.scheduleId) await ScheduleService.addCourseToSchedule(props.scheduleId, props.id);
    props.onUpdate(props.id, true);
  };

  const handleRemoveCourse = async () => {
    if (props.scheduleId)
      await ScheduleService.removeCourseFromSchedule(props.scheduleId, props.id);
    props.onUpdate(props.id, false);
  };
  const missingReasons = getMissingDataReasons(props);
  const hasMissingData = missingReasons.length > 0;

  return (
    <tr>
      <td>
        <code>{props.id}</code>
      </td>
      <td className="text-dark fw-500">{props.name}</td>
      <td className="text-muted">{props.faculty}</td>
      <td>{props.terms.join(', ')}</td>
      <td>
        <span className="text-dark">{props.ects}</span>
      </td>
      {props.scheduleId ? (
        <td className="text-end">
          {props.isAdded ? (
            <button onClick={handleRemoveCourse} className="btn btn-sm btn-outline-danger">
              <i className="bi bi-trash me-1"></i>Remove
            </button>
          ) : (
            <button onClick={handleAddCourse} className="btn btn-sm btn-outline-success">
              <i className="bi bi-plus-circle me-1"></i>Add
            </button>
          )}
        </td>
      ) : (
        <td className="text-end">
          <button className="btn btn-sm btn-outline-secondary" disabled>
            <i className="bi bi-lock"></i>
          </button>
        </td>
      )}
      <td>
        <div className="d-flex align-items-center justify-content-center">
          {hasMissingData && (
            <i
              className="bi bi-exclamation-circle-fill text-warning fs-5"
              title={missingReasons.join(', ')}
              aria-label={`Missing data: ${missingReasons.join(', ')}`}
              role="img"
            />
          )}
        </div>
      </td>
    </tr>
  );
}
