import { Link } from 'react-router-dom';
import { ScheduleService } from '../../services/ScheduleService';

export interface ISchedule {
  id: number;
  name: string;
  semesterNumber: number;
  dateCreated: string;
}

interface ScheduleItemProps extends ISchedule {
  refresh: () => void;
}

export default function ScheduleItem(props: ScheduleItemProps) {
  const handleDelete = async () => {
    await ScheduleService.deleteSchedule(props.id);
    props.refresh();
  };

  const handleCopy = async () => {
    await ScheduleService.copySchedule(props.id);
    props.refresh();
  };

  return (
    <div className="list-group-item d-flex justify-content-between align-items-center m-3 shadow-sm">
      <div>
        <Link to={`/schedules/${props.id}`}>
          <h3 className="mb-1">{props.name}</h3>
        </Link>
        <h5>semester: {props.semesterNumber}</h5>
        <small>{new Date(props.dateCreated).toDateString()}</small>
      </div>

      <div className="btn-group">
        <button className="btn btn-primary btn-sm" onClick={handleCopy}>
          Copy
        </button>
        <button className="btn btn-danger btn-sm" onClick={handleDelete}>
          Delete
        </button>
      </div>
    </div>
  );
}
