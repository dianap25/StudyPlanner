import type { IScheduleCourse } from './ScheduleDetails';
import { getMissingDataReasons } from '../../utils/courseMissingData';

interface ScheduleCourseProps extends IScheduleCourse {
  onUpdate: (courseId: string) => void;
}

export default function ScheduleCourseItem(props: ScheduleCourseProps) {

  const missingReasons = getMissingDataReasons({
    terms: props.terms,
    ects: props.ects,
  });


  const handleRemoveCourse = (id: string) => {
    props.onUpdate(id);
  };
  const hasMissingData = missingReasons.length > 0;

  return (
    <li className="list-group-item d-flex justify-content-between align-items-center mb-3 p-2 border rounded bg-light">
      <div className="d-flex align-items-center gap-2">
        {hasMissingData && (
          <i
            className="bi bi-exclamation-circle-fill text-danger fs-4"
            title={missingReasons.join(", ")}
            aria-label={`Missing data: ${missingReasons.join(", ")}`}
            role="img"
          />
        )}

        <span>{props.name}</span>
      </div>

      <button onClick={() => handleRemoveCourse(props.id)} className="btn btn-sm btn-primary">
        Remove
      </button>
    </li>
  );
}
