import { useEffect, useState, type ChangeEvent, type FormEvent } from "react";
import axios, { type AxiosError } from "axios";
import { useNavigate } from "react-router-dom";

interface Faculty {
    id: string;
    name: string;
}

interface Programme {
    id: string;
    name: string;
    facultyId: string;
}

export default function SettingsPage() {
    const navigate = useNavigate();

    const [faculties, setFaculties] = useState<Faculty[]>([]);
    const [programmes, setProgrammes] = useState<Programme[]>([]);

    const [name, setName] = useState<string>("");
    const [selectedFacultyId, setSelectedFacultyId] = useState<string>("");
    const [selectedProgrammeId, setSelectedProgrammeId] = useState<string>("");
    const [semester, setSemester] = useState<string>("");

    const [loading, setLoading] = useState<boolean>(true);
    const [saving, setSaving] = useState<boolean>(false);
    const [error, setError] = useState<string>("");
    const [success, setSuccess] = useState<string>("");

    const fetchFaculties = async () => {
        setLoading(true);
        setError("");

        try {
            const res = await axios.get<Faculty[]>("https://localhost:5001/api/faculties");
            setFaculties(res.data);
        } catch (err: unknown) {
            const axiosErr = err as AxiosError<{ error?: string }>;
            setError(
                axiosErr.response?.data?.error ||
                axiosErr.message ||
                "Failed to load faculties"
            );
        } finally {
            setLoading(false);
        }
    };

    const fetchProgrammes = async (facultyId: string) => {
        if (!facultyId) {
            setProgrammes([]);
            setSelectedProgrammeId("");
            return;
        }

        setError("");
        try {
            const res = await axios.get<Programme[]>(
                "https://localhost:5001/api/programmes",
                { params: { facultyId } }
            );
            setProgrammes(res.data);
            setSelectedProgrammeId("");
        } catch (err: unknown) {
            const axiosErr = err as AxiosError<{ error?: string }>;
            setError(
                axiosErr.response?.data?.error ||
                axiosErr.message ||
                "Failed to load programmes"
            );
        }
    };

    useEffect(() => {
        fetchFaculties();
    }, []);

    const handleFacultyChange = (e: ChangeEvent<HTMLSelectElement>) => {
        const value = e.target.value;
        setSelectedFacultyId(value);
        fetchProgrammes(value);
    };

    const handleProgrammeChange = (e: ChangeEvent<HTMLSelectElement>) => {
        setSelectedProgrammeId(e.target.value);
    };

    const handleSemesterChange = (e: ChangeEvent<HTMLInputElement>) => {
        setSemester(e.target.value);
    };

    const handleNameChange = (e: ChangeEvent<HTMLInputElement>) => {
        setName(e.target.value);
    };

    const handleSubmit = async (e: FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        setError("");
        setSuccess("");

        if (!name || !selectedFacultyId || !selectedProgrammeId || !semester) {
            setError("Please fill name, faculty, programme and semester.");
            return;
        }

        const token = localStorage.getItem("token");
        if (!token) {
            setError("You are not authenticated.");
            return;
        }

        setSaving(true);

        try {
            await axios.post(
                "https://localhost:5001/api/select-faculty-programme",
                {
                    name,
                    semesterNumber: Number(semester),
                    facultyId: selectedFacultyId,
                    programmeId: selectedProgrammeId
                },
                {
                    headers: {
                        Authorization: `Bearer ${token}`,
                        "Content-Type": "application/json"
                    }
                }
            );

            setSuccess("Profile updated successfully.");
            navigate("/login");
        } catch (err: unknown) {
            const axiosErr = err as AxiosError<unknown>;
            const data = axiosErr.response?.data;

            if (Array.isArray(data)) {
                setError(
                    data
                        .map((x: { description?: string }) => x.description ?? "")
                        .filter(Boolean)
                        .join(" | ")
                );
            } else if (data && typeof data === "object" && "title" in data) {
                setError((data as { title: string }).title);
            } else {
                const errorMsg =
                    (data as { error?: string } | undefined)?.error ||
                    axiosErr.message ||
                    "Failed to update profile.";

                setError(errorMsg);
            }
        } finally {
            setSaving(false);
        }
    };

    return (
        <div className="container p-3">
            <div className="card">
                <div className="card-header">
                    <h5 className="mb-0">Profile settings</h5>
                </div>

                <div className="card-body">
                    {loading ? (
                        <div
                            className="d-flex justify-content-center align-items-center"
                            style={{ minHeight: 120 }}
                        >
                            <div className="spinner-border" role="status">
                                <span className="visually-hidden">Loading...</span>
                            </div>
                        </div>
                    ) : (
                        <form onSubmit={handleSubmit}>
                            {error && <div className="alert alert-danger">{error}</div>}
                            {success && <div className="alert alert-success">{success}</div>}

                            <div className="mb-3">
                                <label className="form-label">Name</label>
                                <input
                                    className="form-control"
                                    type="text"
                                    value={name}
                                    onChange={handleNameChange}
                                />
                            </div>

                            <div className="mb-3">
                                <label className="form-label">Faculty</label>
                                <select
                                    className="form-select"
                                    value={selectedFacultyId}
                                    onChange={handleFacultyChange}
                                >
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
                                    onChange={handleProgrammeChange}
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

                            <div className="mb-3">
                                <label className="form-label">Current semester</label>
                                <input
                                    type="number"
                                    min={1}
                                    max={20}
                                    className="form-control"
                                    value={semester}
                                    onChange={handleSemesterChange}
                                />
                            </div>

                            <button
                                type="submit"
                                className="btn btn-primary"
                                disabled={saving}
                            >
                                {saving ? "Saving..." : "Save profile"}
                            </button>
                        </form>
                    )}
                </div>
            </div>
        </div>
    );
}
