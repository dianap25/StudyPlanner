import { useParams } from 'react-router-dom';
import CoursesView from './CoursesView';

export default function CourseSelection() {
  const { id } = useParams();

  return <CoursesView scheduleId={id} />;
}
