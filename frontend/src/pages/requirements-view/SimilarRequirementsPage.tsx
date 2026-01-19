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

export function SimilarRequirementsPage() {
  const { scheduleId } = useParams<{ scheduleId: string }>();
  const { id } = useParams<{ id: string }>();
  const [rows, setRows] = useState<RequirementRow[]>([{ className: '', ects: 0 }]);
  const navigate = useNavigate();

  useEffect(() => {
    async function load() {
      if (!scheduleId) return;
      const res = await api.get<ScheduleResponse>(`/requirements/${id}`);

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

async function copyall() {
    await api.put(`/requirements/copy/${scheduleId}`, {
      requirements: rows.map((r) => ({
        className: r.className,
        ects: r.ects,
      })),
    });
  }
async function copyrow(i: number) {
    const r=rows[i];
    await api.put(`/requirements/copy/${scheduleId}`, {
      requirements: [{
        className: r.className,
        ects: r.ects,
      }
      ],
    });
  }


  return (
    <div className="container p-4">
      <div className="card shadow-sm">
        <div className="card-header bg-light">
          <h2 className="text-dark mb-0">Edit Semester Requirements</h2>
        </div>
        <div className="card-body">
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
                    <td className="p-3 text-start">
                      {r.className}
                    </td>
                    <td className="p-3 text-start">
                      {r.ects}
                    </td>

                    <td className="text-center">
                      <button
                        className="btn btn-sm btn-outline-info"
                        title="Copy requirement"
                        onClick={() => copyrow(i)}
                      >
                        <i className="bi bi-files"></i>
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          <div className="button-container mt-3">
            <button onClick={() => navigate(-1)} className="btn btn-secondary">
              <i className="bi bi-arrow-left me-2"></i>Back
            </button>
            <button onClick={() => copyall()} className="btn btn-outline-info">
              <i className="bi bi-files me-2"></i>Copy all
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
