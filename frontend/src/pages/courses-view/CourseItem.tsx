import type { ICourse } from './CoursesView';

interface CourseItemProps extends ICourse {
  isSelect: boolean;
}

export default function CourseItem(props: CourseItemProps) {
  return (
    <tr>
      <td>{props.id}</td>
      <td>{props.name}</td>
      <td>{props.faculty}</td>
      <td>{props.terms.join(', ')}</td>
      <td>{props.ects}</td>
      {props.isSelect ? (
        <td className="text-end">
          <button className="btn btn-outline-primary">Add to schedule</button>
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
