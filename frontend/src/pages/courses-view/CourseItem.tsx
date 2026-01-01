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
      <td>{props.id}</td>
      <td>{props.name}</td>
      <td>{props.faculty}</td>
      <td>{props.terms.join(', ')}</td>
      <td>{props.ects}</td>
      {props.scheduleId ? (
        <td className="text-end">
          {props.isAdded ? (
            <button onClick={handleRemoveCourse} className="btn btn-outline-danger">
              Remove from schedule
            </button>
          ) : (
            <button onClick={handleAddCourse} className="btn btn-outline-primary">
              Add to schedule
            </button>
          )}
        </td>
      ) : (
        <td className="text-end">
          <button className="btn btn-outline-primary" disabled>
            <i className="bi bi-lock fs-4"></i>
          </button>
        </td>
      )}
      <td>
        <div className="d-flex align-items-center gap-2">

          {hasMissingData && (
            <i
              className="bi bi-exclamation-circle-fill text-danger fs-4"
              title={missingReasons.join(", ")}
              aria-label={`Missing data: ${missingReasons.join(", ")}`}
              role="img"
            />
          )}
        </div>
      </td>
    </tr>
  );
}
