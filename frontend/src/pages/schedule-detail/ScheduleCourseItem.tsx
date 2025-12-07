import type { IScheduleCourse } from './ScheduleDetails';

interface ScheduleCourseProps extends IScheduleCourse {
  onUpdate: (courseId: string) => void;
}

export default function ScheduleCourseItem(props: ScheduleCourseProps) {
  const handleRemoveCourse = (id: string) => {
    props.onUpdate(id);
  };
  return (
    <div className="mb-3">
      <p key={props.id}>{props.name}</p>
      <button onClick={() => handleRemoveCourse(props.id)} className="btn btn-primary">
        Remove
      </button>
    </div>
  );
}
