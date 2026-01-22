import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import api from '../../api.ts';

interface RequirementRow {
  className: string;
  ects: number;
}

interface RequirementResponse {
  className: string;
  ects: number;
}

interface ScheduleResponse {
  requirements: RequirementResponse[];
}

export function RequirementsPage() {
  const { scheduleId } = useParams<{ scheduleId: string }>();
  const [rows, setRows] = useState<RequirementRow[]>([{ className: '', ects: 0 }]);
  const [error, setError] = useState('');
  const navigate = useNavigate();

  useEffect(() => {
    async function load() {
      if (!scheduleId) return;
      const res = await api.get<ScheduleResponse>(`/requirements/${scheduleId}`);

      const mapped = res.data.requirements.map((r) => ({
        className: r.className ?? '',
        ects: r.ects ?? 0,
      }));
      setRows(mapped);
    }

    load();
  }, [scheduleId]);

  function addRow() {
    setRows([...rows, { className: '', ects: 0 }]);
  }

  function updateRow<K extends keyof RequirementRow>(
    index: number,
    field: K,
    value: RequirementRow[K],
  ) {
    setError('');
    const copy = [...rows];
    copy[index] = { ...copy[index], [field]: value };
    setRows(copy);
  }

  function removeRow(index: number) {
    setRows(rows.filter((_, i) => i !== index));
  }

  function validate(): boolean {
    for (const row of rows) {
      if (!row.className.trim() || row.ects < 0) {
        return false;
      }
    }
    return true;
  }

  async function save() {
    if (!validate()) {
      setError('Invalid input');
      return;
    }
    setError('');
    await api.put(`/requirements/${scheduleId}`, {
      requirements: rows.map((r) => ({
        className: r.className,
        ects: r.ects,
      })),
    });

    const res = await api.get<ScheduleResponse>(`/requirements/${scheduleId}`);
    const mapped = res.data.requirements.map((r) => ({
      className: r.className ?? '',
      ects: r.ects ?? 0,
    }));
    setRows(mapped);
  }

  return (
    <div className="container p-4">
      <div className="card shadow-sm">
        <div className="card-header bg-light">
          <h2 className="text-dark mb-0">Edit Semester Requirements</h2>
        </div>
        <div className="card-body">
          <div className="table-responsive">
            <table className="table table-hover">
              <thead className="table-light">
                <tr>
                  <th className="text-dark">Programme Class</th>
                  <th className="text-dark">ECTS</th>
                </tr>
              </thead>
              <tbody>
                {rows.map((r, i) => (
                  <tr key={i}>
                    <td className="p-0">
                      <input
                        value={r.className}
                        onChange={(e) => updateRow(i, 'className', e.target.value)}
                        className="form-control"
                        placeholder="Enter class name"
                      />
                    </td>
                    <td className="p-0">
                      <input
                        type="number"
                        value={r.ects}
                        className="form-control"
                        onChange={(e) => updateRow(i, 'ects', Number(e.target.value))}
                        placeholder="ECTS"
                      />
                    </td>

                    <td className="text-center">
                      <button
                        className="btn btn-sm btn-outline-danger"
                        onClick={() => removeRow(i)}
                        title="Remove requirement"
                      >
                        <i className="bi bi-trash"></i>
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <div>{error && <p className="alert alert-danger mt-3">{error}</p>}</div>

          <div className="d-flex align-items-center justify-content-between">
            <div className="button-container mt-3">
              <button onClick={() => navigate(-1)} className="btn btn-secondary">
                <i className="bi bi-arrow-left me-2"></i>Back
              </button>
              <button onClick={save} className="btn btn-primary">
                <i className="bi bi-check me-2"></i>Save
              </button>
            </div>

            <div className="button-container mt-3">
              <button onClick={addRow} className="btn btn-outline-primary">
                <i className="bi bi-plus me-2"></i>Add Row
              </button>
              <button
                onClick={() => navigate(`/requirements/${scheduleId}/browse`)}
                className="btn btn-primary"
              >
                <i className="bi bi-search me-2"></i>Browse requirements
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
