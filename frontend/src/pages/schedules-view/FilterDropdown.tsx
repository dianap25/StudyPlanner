interface FilterDropdownProps {
  filter: string;
  orderAsc: boolean;
  setFilter: (filter: string) => void;
  setOrderAsc: (isAsc: boolean) => void;
  availableSemesters: Array<string>;
}

export default function FilterDropdown(props: FilterDropdownProps) {
  return (
    <div className="btn-group gap-2" role="group">
      <button
        className="btn btn-outline-secondary"
        onClick={() => {
          props.setOrderAsc(!props.orderAsc);
        }}
        title={props.orderAsc ? 'Sort ascending' : 'Sort descending'}
      >
        <i className={`bi ${props.orderAsc ? 'bi-sort-up' : 'bi-sort-down'}`}></i>
        <span className="ms-2">Sort</span>
      </button>

      <button
        className="btn btn-outline-primary dropdown-toggle"
        type="button"
        data-bs-toggle="dropdown"
        aria-expanded="false"
      >
        {props.filter} Semester
      </button>
      <ul className="dropdown-menu">
        {props.availableSemesters.map((semester) => (
          <li key={semester}>
            <button className="dropdown-item" onClick={() => props.setFilter(semester)}>
              {semester} Semester
            </button>
          </li>
        ))}
      </ul>
    </div>
  );
}
