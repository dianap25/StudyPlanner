import type { IScheduleCourse } from './ScheduleDetails';

interface ScheduleCourseProps extends IScheduleCourse {
  onUpdate: (courseId: string) => void;
}

export default function ScheduleCourseItem(props: ScheduleCourseProps) {
  const handleRemoveCourse = (id: string) => {
    props.onUpdate(id);
  };
  return (
    <li className="list-group-item d-flex justify-content-between align-items-center mb-3 p-2 border rounded bg-light">
      <span>{props.name}</span>
      <button onClick={() => handleRemoveCourse(props.id)} className="btn btn-sm btn-primary">
        Remove
      </button>
    </li>
  );
}
