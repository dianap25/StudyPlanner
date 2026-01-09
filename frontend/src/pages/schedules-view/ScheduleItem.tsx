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
    <div className="list-group-item bg-light border-bottom d-flex justify-content-between align-items-center p-3 hover-light border rounded">
      <div>
        <Link to={`/schedules/${props.id}`} className="text-decoration-none">
          <h4 className="mb-1 text-dark">{props.name}</h4>
        </Link>
        <h5 className="text-muted mb-1">Semester: {props.semesterNumber}</h5>
        <small className="text-secondary">{new Date(props.dateCreated).toDateString()}</small>
      </div>

      <div className="btn-group" role="group">
        <button className="btn btn-outline-info" onClick={handleCopy} title="Copy schedule">
          <i className="bi bi-files me-1"></i>Copy
        </button>
        <button className="btn btn-outline-danger" onClick={handleDelete} title="Delete schedule">
          <i className="bi bi-trash me-1"></i>Delete
        </button>
      </div>
    </div>
  );
}
