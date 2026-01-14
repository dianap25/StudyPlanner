import { useCallback, useEffect, useMemo, useState, type ChangeEvent, type FormEvent } from 'react';
import { useNavigate } from 'react-router-dom';
import { type AxiosError } from 'axios';
import {
  deleteCurrentUser,
  getFaculties,
  getProgrammes,
  getUserSettings,
  updateUserSettings,
  type Faculty,
  type Programme,
} from '../../services/SettingsService';

function extractAxiosErrorMessage(err: unknown, fallback: string): string {
  const axiosErr = err as AxiosError<unknown>;
  const data = axiosErr.response?.data as unknown;

  if (Array.isArray(data)) {
    return data
      .map((x: { description?: string }) => x.description ?? '')
      .filter(Boolean)
      .join(' | ') || fallback;
  }

  if (data && typeof data === 'object' && 'errors' in data) {
    const errors = (data as { errors: Record<string, string[]> }).errors;
    const msg = Object.entries(errors)
      .map(([field, messages]) => `${field}: ${messages.join(', ')}`)
      .join(' | ');
    return msg || fallback;
  }

  if (data && typeof data === 'object' && 'title' in data) {
    const title = (data as { title?: string }).title;
    return title || fallback;
  }

  const apiError = (data as { error?: string } | undefined)?.error;
  return apiError || axiosErr.message || fallback;
}

export default function SettingsPage() {
  const navigate = useNavigate();

  const [faculties, setFaculties] = useState<Faculty[]>([]);
  const [programmes, setProgrammes] = useState<Programme[]>([]);

  const [name, setName] = useState('');
  const [selectedFacultyId, setSelectedFacultyId] = useState('');
  const [selectedProgrammeId, setSelectedProgrammeId] = useState('');
  const [semester, setSemester] = useState('');

  const [oldPassword, setOldPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [confirmNewPassword, setConfirmNewPassword] = useState('');

  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');

  const isAuthenticated = useMemo(() => !!localStorage.getItem('token'), []);

  const loadProgrammes = useCallback(async (facultyId: string) => {
    if (!facultyId) {
      setProgrammes([]);
      setSelectedProgrammeId('');
      return;
    }

    try {
      const list = await getProgrammes(facultyId);
      setProgrammes(list);
    } catch (e: unknown) {
      setError(extractAxiosErrorMessage(e, 'Failed to load programmes'));
    }
  }, []);

  const init = useCallback(async () => {
    setLoading(true);
    setError('');
    setSuccess('');

    if (!isAuthenticated) {
      setError('You are not authenticated.');
      setLoading(false);
      return;
    }

    try {
      const facultiesList = await getFaculties();
      setFaculties(facultiesList);

      const settings = await getUserSettings();
      setName(settings.name ?? '');
      setSemester(settings.semesterNumber?.toString() ?? '');

      const currentFaculty = facultiesList.find((f) => f.name === settings.facultyId);

      if (currentFaculty) {
        setSelectedFacultyId(currentFaculty.id);

        const programmesList = await getProgrammes(currentFaculty.id);
        setProgrammes(programmesList);

        const currentProgramme = programmesList.find((p) => p.name === settings.programmeId);
        setSelectedProgrammeId(currentProgramme?.id ?? '');
      } else {
        setSelectedFacultyId('');
        setSelectedProgrammeId('');
        setProgrammes([]);
      }
    } catch (e: unknown) {
      setError(extractAxiosErrorMessage(e, 'Failed to load current settings.'));
    } finally {
      setLoading(false);
    }
  }, [isAuthenticated]);

  useEffect(() => {
    void init();
  }, [init]);

  const onFacultyChange = (e: ChangeEvent<HTMLSelectElement>) => {
    const value = e.target.value;
    setSelectedFacultyId(value);
    setSelectedProgrammeId('');
    void loadProgrammes(value);
  };

  const onSubmit = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setError('');
    setSuccess('');

    if (!isAuthenticated) {
      setError('You are not authenticated.');
      return;
    }

    if (!name || !selectedFacultyId || !selectedProgrammeId || !semester) {
      setError('Please fill name, faculty, programme and semester.');
      return;
    }

    const isPasswordChangeRequested =
      oldPassword !== '' || newPassword !== '' || confirmNewPassword !== '';

    if (isPasswordChangeRequested) {
      if (!oldPassword || !newPassword || !confirmNewPassword) {
        setError('Please fill all password fields to change password.');
        return;
      }
      if (newPassword !== confirmNewPassword) {
        setError('New passwords do not match.');
        return;
      }
    }

    const semesterNumber = Number(semester);
    if (Number.isNaN(semesterNumber) || semesterNumber < 1) {
      setError('Semester must be a positive number.');
      return;
    }

    setSaving(true);

    try {
      await updateUserSettings({
        oldPassword,
        newPassword,
        name,
        semesterNumber,
        programmeId: selectedProgrammeId,
      });

      setSuccess('Settings updated successfully.');
      setOldPassword('');
      setNewPassword('');
      setConfirmNewPassword('');

      navigate('/');
    } catch (e: unknown) {
      setError(extractAxiosErrorMessage(e, 'Failed to update settings.'));
    } finally {
      setSaving(false);
    }
  };

  const onDeleteUser = async () => {
    setError('');
    setSuccess('');

    if (!isAuthenticated) {
      setError('You are not authenticated.');
      return;
    }

    const confirmed = window.confirm(
      'Are you sure you want to delete your account? This cannot be undone.',
    );
    if (!confirmed) return;

    setSaving(true);

    try {
      await deleteCurrentUser();

      localStorage.removeItem('token');
      navigate('/login');
    } catch (e: unknown) {
      setError(extractAxiosErrorMessage(e, 'Failed to delete account.'));
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="container p-3">
      <div className="card">
        <div className="card-header bg-light">
          <h5 className="mb-0">Profile & password settings</h5>
        </div>

        <div className="card-body">
          {loading ? (
            <div className="d-flex justify-content-center align-items-center" style={{ minHeight: 120 }}>
              <div className="spinner-border" role="status">
                <span className="visually-hidden">Loading...</span>
              </div>
            </div>
          ) : (
            <form onSubmit={onSubmit}>
              {error && <div className="alert alert-danger">{error}</div>}
              {success && <div className="alert alert-success">{success}</div>}

              <h6 className="mb-3">Profile</h6>

              <div className="mb-3">
                <label className="form-label">Name</label>
                <input className="form-control" type="text" value={name} onChange={(e) => setName(e.target.value)} />
              </div>

              <div className="mb-3">
                <label className="form-label">Faculty</label>
                <select className="form-select" value={selectedFacultyId} onChange={onFacultyChange}>
                  <option value="">-- Select faculty --</option>
                  {faculties.map((f) => (
                    <option key={f.id} value={f.id}>
                      {f.name}
                    </option>
                  ))}
                </select>
              </div>

              <div className="mb-3">
                <label className="form-label">Programme</label>
                <select
                  className="form-select"
                  value={selectedProgrammeId}
                  onChange={(e) => setSelectedProgrammeId(e.target.value)}
                  disabled={!selectedFacultyId || programmes.length === 0}
                >
                  <option value="">-- Select programme --</option>
                  {programmes.map((p) => (
                    <option key={p.id} value={p.id}>
                      {p.name}
                    </option>
                  ))}
                </select>
              </div>

              <div className="mb-4">
                <label className="form-label">Current semester</label>
                <input
                  type="number"
                  min={1}
                  max={20}
                  className="form-control"
                  value={semester}
                  onChange={(e) => setSemester(e.target.value)}
                />
              </div>

              <h6 className="mb-3">Password</h6>

              <div className="mb-3">
                <label className="form-label">Current password</label>
                <input
                  type="password"
                  className="form-control"
                  value={oldPassword}
                  onChange={(e) => setOldPassword(e.target.value)}
                />
              </div>

              <div className="mb-3">
                <label className="form-label">New password</label>
                <input
                  type="password"
                  className="form-control"
                  value={newPassword}
                  onChange={(e) => setNewPassword(e.target.value)}
                />
              </div>

              <div className="mb-4">
                <label className="form-label">Confirm new password</label>
                <input
                  type="password"
                  className="form-control"
                  value={confirmNewPassword}
                  onChange={(e) => setConfirmNewPassword(e.target.value)}
                />
              </div>

              <div className="d-flex gap-2">
                <button type="submit" className="btn btn-primary" disabled={saving}>
                  {saving ? 'Saving...' : 'Save settings'}
                </button>

                <button
                  type="button"
                  className="btn btn-outline-danger ms-auto"
                  onClick={onDeleteUser}
                  disabled={saving}
                >
                  Delete account
                </button>
              </div>
            </form>
          )}
        </div>
      </div>
    </div>
  );
}
