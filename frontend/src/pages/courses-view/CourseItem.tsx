import { ScheduleService } from '../../services/ScheduleService';
import type { ICourse } from './CoursesView';

interface CourseItemProps extends ICourse {
  scheduleId?: string;
}

export default function CourseItem(props: CourseItemProps) {
  const handleAddCourse = async () => {
    if (props.scheduleId) await ScheduleService.addCourseToSchedule(props.scheduleId, props.id);
  };

  return (
    <tr>
      <td>{props.id}</td>
      <td>{props.name}</td>
      <td>{props.faculty}</td>
      <td>{props.terms.join(', ')}</td>
      <td>{props.ects}</td>
      {props.scheduleId ? (
        <td className="text-end">
          <button onClick={() => handleAddCourse()} className="btn btn-outline-primary">
            Add to schedule
          </button>
        </td>
      ) : (
        <td className="text-end">
          <button className="btn btn-outline-primary" disabled>
            <i className="bi bi-lock fs-4"></i>
          </button>
        </td>
      )}
    </tr>
  );
}
