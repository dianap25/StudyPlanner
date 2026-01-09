import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';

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
  const navigate = useNavigate();

  useEffect(() => {
    async function load() {
      if (!scheduleId) return;
      const res = await fetch(`/api/requirements/${scheduleId}`);
      if (res.ok) {
        const data: ScheduleResponse = await res.json();
        const mapped = data.requirements.map((r) => ({
          className: r.className ?? '',
          ects: r.ects ?? 0,
        }));
        setRows(mapped);
      }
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
    const copy = [...rows];
    copy[index] = { ...copy[index], [field]: value };
    setRows(copy);
  }

  async function save() {
    await fetch(`/api/requirements/${scheduleId}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        requirements: rows.map((r) => ({
          className: r.className,
          ects: r.ects,
        })),
      }),
    });

    const res = await fetch(`/api/requirements/${scheduleId}`);
    if (res.ok) {
      const data: ScheduleResponse = await res.json();
      const mapped = data.requirements.map((r) => ({
        className: r.className ?? '',
        ects: r.ects ?? 0,
      }));
      setRows(mapped);
    }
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
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <div className="button-container mt-3">
            <button onClick={() => navigate(-1)} className="btn btn-secondary">
              <i className="bi bi-arrow-left me-2"></i>Back
            </button>
            <button onClick={addRow} className="btn btn-outline-primary">
              <i className="bi bi-plus me-2"></i>Add Row
            </button>
            <button onClick={save} className="btn btn-primary">
              <i className="bi bi-check me-2"></i>Save
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
