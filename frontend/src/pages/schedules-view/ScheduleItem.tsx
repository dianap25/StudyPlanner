import { useState } from 'react';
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
  const [isDeleting, setIsDeleting] = useState(false);
  const [isCopying, setIsCopying] = useState(false);

  const handleDelete = async () => {
    setIsDeleting(true);
    try {
      await ScheduleService.deleteSchedule(props.id);
      props.refresh();
    } finally {
      setIsDeleting(false);
    }
  };

  const handleCopy = async () => {
    setIsCopying(true);
    try {
      await ScheduleService.copySchedule(props.id);
      props.refresh();
    } finally {
      setIsCopying(false);
    }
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
        <button
          className="btn btn-outline-info"
          onClick={handleCopy}
          disabled={isCopying || isDeleting}
        >
          <i className="bi bi-files me-1"></i>
          {isCopying ? 'Copying...' : 'Copy'}
        </button>
        <button
          className="btn btn-outline-danger"
          onClick={handleDelete}
          disabled={isDeleting || isCopying}
        >
          <i className="bi bi-trash me-1"></i>
          {isDeleting ? 'Deleting...' : 'Delete'}
        </button>
      </div>
    </div>
  );
}
