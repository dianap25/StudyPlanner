export interface ISchedule {
  id: number;
  name: string;
  semesterNumber: number;
  dateCreated: string;
}

export default function ScheduleItem(props: ISchedule) {
  return (
    <div className="list-group-item d-flex justify-content-between align-items-center">
      <div>
        <h3 className="mb-1">{props.name}</h3>
        <h5>semester: {props.semesterNumber}</h5>
        <small>{new Date(props.dateCreated).toDateString()}</small>
      </div>

      <div className="btn-group">
        <button className="btn btn-outline-primary btn-sm">Copy</button>
        <button className="btn btn-outline-danger btn-sm">Delete</button>
      </div>
    </div>
  );
}
