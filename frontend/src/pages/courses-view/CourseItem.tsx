import type { ICourse } from './CoursesView';

export default function CourseItem(props: ICourse) {
  return (
    <tr>
      <td>{props.id}</td>
      <td>{props.name}</td>
      <td>{props.ects}</td>
      <td>{props.faculty}</td>
      <td>{props.terms.join(', ')}</td>
      <td className="text-end">
        <button className="btn btn-outline-primary">Add to schedule</button>
      </td>
    </tr>
  );
}
