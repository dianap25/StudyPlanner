import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import api from '../../api.ts';

interface SimilarSchedule 
{
    id: number;
    username: string;
    name: string;
    dateCreated: string;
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
        <table className="table table-hover table-bordered">
            <thead className="table-light">
            <tr>
                <th className="text-dark p-4 ms-3">User</th>
                <th className="text-dark p-4 ms-3">Schedule name</th>
                <th className="text-dark p-4 ms-3">Created</th>
                <th className="text-dark p-4 ms-3">Requirements</th>
            </tr>
            </thead>
              <tbody>
                {schedules.map(s =>
                  <tr key={s.id}>
                    <td className="p-3 text-center">
                        {s.username}
                    </td>
                    <td className="p-3 text-center">
                        {s.name}
                    </td>
                    <td className="p-3 text-center">
                        {new Date(s.dateCreated).toLocaleDateString()}
                    </td>
                    <td className="p-3 d-flex justify-content-center">
                      <div className="button-container me-5">
                      <button
                        className="btn btn-sm btn-outline-info"
                        title="View"
                        onClick={() => navigate(`/requirements/${scheduleId}/similar/${s.id}`)}
                      >
                        View
                      </button>
                      </div>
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