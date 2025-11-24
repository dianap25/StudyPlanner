interface FilterDropdownProps {
  filter: string;
  orderAsc: boolean;
  setFilter: (filter: string) => void;
  setOrderAsc: (isAsc: boolean) => void;
  availableSemesters: Array<string>;
}

export default function FilterDropdown(props: FilterDropdownProps) {
  return (
    <div className="btn-group m-3">
      <button
        className="btn btn-secondary"
        onClick={() => {
          props.setOrderAsc(!props.orderAsc);
        }}
      >
        <i
          className={`bi ${props.orderAsc ? "bi-sort-up" : "bi-sort-down"}`}
        ></i>
        Sort
      </button>

      <button
        className="btn btn-primary dropdown-toggle"
        type="button"
        data-bs-toggle="dropdown"
        aria-expanded="false"
      >
        {props.filter} Semester
      </button>
      <ul className="dropdown-menu">
        {props.availableSemesters.map((semester) => (
          <li key={semester}>
            <button
              className="dropdown-item"
              onClick={() => props.setFilter(semester)}
            >
              {semester} Semester
            </button>
          </li>
        ))}
      </ul>
    </div>
  );
}
