import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import api from '../../api.ts';

interface CourseWithClass {
  id: string;
  name: string;
  ects: number;
  progClassId?: number;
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
  const navigate = useNavigate();

  useEffect(() => {
    async function fetchCourses() {
      setLoading(true);
      try {
        const res = await api.get(`/progclasses/${scheduleId}/courses`);
        setCourses(res.data);
      } finally {
        setLoading(false);
      }
    }

    fetchCourses();
  }, [scheduleId]);

  useEffect(() => {
    async function fetchClasses() {
      try {
        const res = await api.get(`/progclasses/${scheduleId}/classes`);
        setClasses(res.data);
      } catch (error) {
        console.error(error);
      }
    }

    fetchClasses();
  }, [scheduleId]);

  const handleClassChange = (courseId: string, classId: number) => {
    setCourses((prev) => prev.map((c) => (c.id === courseId ? { ...c, progClassId: classId } : c)));
  };

  const handleSave = async () => {
    const payload = courses.map((c) => ({
      CourseId: c.id,
      ProgClassId: c.progClassId ?? null,
    }));
    await api.put(`/progclasses/${scheduleId}/assign-class`, payload);
  };

  return (
    <div className="container p-4">
      <div className="card shadow-sm">
        <div className="card-header bg-light d-flex justify-content-between align-items-center">
          <h2 className="mb-0 text-dark">Assign Programme Classes</h2>
        </div>
        <div className="card-body">
          <div className="row">
            <div className="col-md-12">
              {loading ? (
                <div
                  className="d-flex justify-content-center align-items-center"
                  style={{ minHeight: 200 }}
                >
                  <div className="spinner-border text-primary" role="status">
                    <span className="visually-hidden">Loading...</span>
                  </div>
                </div>
              ) : (
                <table className="table table-striped">
                  <thead>
                    <tr>
                      <th>Course Name</th>
                      <th>ECTS</th>
                      <th>Programme Class</th>
                    </tr>
                  </thead>
                  <tbody>
                    {courses.map((course) => (
                      <tr key={course.id}>
                        <td>{course.name}</td>
                        <td>{course.ects}</td>
                        <td>
                          <select
                            className="form-select form-select-sm"
                            value={course.progClassId ?? ''}
                            onChange={(e) => handleClassChange(course.id, Number(e.target.value))}
                          >
                            <option value="">select class</option>
                            {classes.map((c) => (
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
              )}
              <div className="d-flex justify-content-end mt-3 gap-2">
                <button onClick={() => navigate(-1)} className="btn btn-secondary">
                  <i className="bi bi-arrow-left me-2"></i>Back
                </button>
                <button className="btn btn-primary me-2" onClick={handleSave}>
                  Save
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
