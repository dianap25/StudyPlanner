import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import api from '../../api.ts';
import {CourseService} from "../../services/CourseService.ts"

interface CourseWithClass {
  id: string;
  name: string;
  ects: number;
  faculty: string;
  terms: string[];
  selectedClassId?: number;
}

interface IProgrammeClass {
  id: number;
  name: string;
}


export function ProgClassesPage() {
    const { scheduleId } = useParams<{ scheduleId: string }>();

    const [courses, setCourses] = useState<CourseWithClass[]>([]);
    const [classes, setClasses] = useState<IProgrammeClass[]>([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        async function fetchCourses() {
        setLoading(true);
        try {
            const res = await CourseService.getCourses(scheduleId);
            setCourses(res.map(c => ({ ...c, selectedClassId: undefined })));
        } finally {
            setLoading(false);
        }
        }

        fetchCourses();
    }, [scheduleId]);

    useEffect(() => {
        async function fetchClasses() {
        try {
            const res = await api.get(`/api/ProgClasses/${scheduleId}/classes`);
            setClasses(res.data);
        } catch {}
        }

        fetchClasses();
    }, [scheduleId]);

    const handleClassChange = (courseId: string, classId: number) => {
        setCourses(prev =>
        prev.map(c => (c.id === courseId ? { ...c, selectedClassId: classId } : c))
        );
    };

    const handleSave = async () => {
        const payload = courses.map(c => ({
        courseId: c.id,
        programmeClassId: c.selectedClassId ?? null,
        }));
        await api.put(`/api/ProgClasses/${scheduleId}/assign-class`, payload)
    };
    return (
    <div className="container p-4">
      <div className="row">
        <div className="col-md-12">
          <table className="table table-striped">
            <thead>
              <tr>
                <th>Course Name</th>
                <th>ECTS</th>
                <th>Programme Class</th>
              </tr>
            </thead>
            <tbody>
              {courses.map(course => (
                <tr key={course.id}>
                  <td>{course.name}</td>
                  <td>{course.ects}</td>
                  <td>{course.faculty}</td>
                  <td>
                    <select
                      className="form-select form-select-sm"
                      value={course.selectedClassId ?? ""}
                      onChange={e =>
                        handleClassChange(course.id, Number(e.target.value))
                      }
                    >
                      <option value="">select class</option>
                      {classes.map(c => (
                        <option key={c.id} value={c.id}>
                          {c.name}
                        </option>
                      ))}
                    </select>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
          <div className="d-flex justify-content-end mt-3">
            <button className="btn btn-primary" onClick={handleSave}>
              Save
            </button>
          </div>
        </div>
      </div>
    </div>
    );
}
