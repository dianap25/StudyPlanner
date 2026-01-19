import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import api from '../../api.ts';

interface SimilarSchedule 
{
    Id: number;
    Username: string;
}

export function BrowseRequirementsPage() {
  const { scheduleId } = useParams<{ scheduleId: string }>();
  const [schedules, setSchedules] = useState<SimilarSchedule[]>([]);
  const navigate = useNavigate();

  useEffect(() => {
  api.get(`/browserequirements/${scheduleId}`)
     .then(res => setSchedules(res.data))
     .catch(err => console.error(err));
    }, [scheduleId]);

return (
    <div className="container p-4">
      <div className="card shadow-sm">
        <div className="card-header bg-light">
            <h2 className="text-dark mb-0">Browse requirements</h2>
        </div>                   
        <table className="table table-hover">
            <thead className="table-light">
            <tr>
                <th className="text-dark">User</th>
                <th className="text-dark">Requirements</th>
            </tr>
            </thead>
              <tbody>
                {schedules.map(s =>
                  <tr key={s.Id}>
                    <td className="p-0">
                        {s.Username}
                    </td>
                    <td className="p-0">
                      <button
                        className="btn btn-sm"
                        title="View"
                      >
                      </button>
                    </td>
                  </tr>
                )}
              </tbody>
            </table>
            <div className="button-container mt-3 mb-3 ms-3">
            <button onClick={() => navigate(-1)} className="btn btn-secondary">
              <i className="bi bi-arrow-left me-2"></i>Back
            </button>
            </div>
        </div>
      </div>
);
}