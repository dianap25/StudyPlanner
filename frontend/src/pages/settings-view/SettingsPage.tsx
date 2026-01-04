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

interface UserSettings {
    name: string;
    semesterNumber: number;
    facultyId: string;
    programmeId: string;
}

export default function SettingsPage() {
    const navigate = useNavigate();

    const [faculties, setFaculties] = useState<Faculty[]>([]);
    const [programmes, setProgrammes] = useState<Programme[]>([]);

    const [name, setName] = useState<string>("");
    const [selectedFacultyId, setSelectedFacultyId] = useState<string>("");
    const [selectedProgrammeId, setSelectedProgrammeId] = useState<string>("");
    const [semester, setSemester] = useState<string>("");

    const [oldPassword, setOldPassword] = useState<string>("");
    const [newPassword, setNewPassword] = useState<string>("");
    const [confirmNewPassword, setConfirmNewPassword] = useState<string>("");

    const [loading, setLoading] = useState<boolean>(true);
    const [saving, setSaving] = useState<boolean>(false);
    const [error, setError] = useState<string>("");
    const [success, setSuccess] = useState<string>("");


    const fetchFaculties = async (): Promise<Faculty[]> => {
        setError("");

        try {
            const res = await axios.get<Faculty[]>("https://localhost:5001/api/faculties");
            setFaculties(res.data);
            return res.data;
        } catch (err: unknown) {
            const axiosErr = err as AxiosError<{ error?: string }>;
            const msg =
                axiosErr.response?.data?.error ||
                axiosErr.message ||
                "Failed to load faculties";
            setError(msg);
            return [];
        }
    };

    const fetchProgrammes = async (facultyId: string): Promise<Programme[]> => {
        if (!facultyId) {
            setProgrammes([]);
            setSelectedProgrammeId("");
            return [];
        }

        setError("");
        try {
            const res = await axios.get<Programme[]>(
                "https://localhost:5001/api/programmes",
                { params: { facultyId } }
            );
            setProgrammes(res.data);
            return res.data;
        } catch (err: unknown) {
            const axiosErr = err as AxiosError<{ error?: string }>;
            const msg =
                axiosErr.response?.data?.error ||
                axiosErr.message ||
                "Failed to load programmes";
            setError(msg);
            return [];
        }
    };

    const fetchUserSettings = async (facultiesList: Faculty[]) => {
        const token = localStorage.getItem("token");
        if (!token) {
            setError("You are not authenticated.");
            return;
        }

        try {
            const res = await axios.get<UserSettings>(
                "https://localhost:5001/api/settings",
                {
                    headers: {
                        Authorization: `Bearer ${token}`
                    }
                }
            );

            const data = res.data;

            setName(data.name ?? "");
            setSemester(data.semesterNumber?.toString() ?? "");

            const currentFaculty = facultiesList.find(
                f => f.name === data.facultyId
            );

            if (currentFaculty) {
                setSelectedFacultyId(currentFaculty.id);
                const programmesList = await fetchProgrammes(currentFaculty.id);

                const currentProgramme = programmesList.find(
                    p => p.name === data.programmeId
                );

                if (currentProgramme) {
                    setSelectedProgrammeId(currentProgramme.id);
                }
            } else {
                setSelectedFacultyId("");
                setSelectedProgrammeId("");
            }
        } catch (err: unknown) {
            const axiosErr = err as AxiosError<{ error?: string }>;
            const msg =
                axiosErr.response?.data?.error ||
                axiosErr.message ||
                "Failed to load current settings.";
            setError(msg);
        }
    };


    useEffect(() => {
        const init = async () => {
            setLoading(true);
            setError("");
            try {
                const facultiesList = await fetchFaculties();
                await fetchUserSettings(facultiesList);
            } finally {
                setLoading(false);
            }
        };

        void init();
    }, []);

    const handleFacultyChange = (e: ChangeEvent<HTMLSelectElement>) => {
        const value = e.target.value;
        setSelectedFacultyId(value);
        void fetchProgrammes(value);
        setSelectedProgrammeId("");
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

    const handleOldPasswordChange = (e: ChangeEvent<HTMLInputElement>) => {
        setOldPassword(e.target.value);
    };

    const handleNewPasswordChange = (e: ChangeEvent<HTMLInputElement>) => {
        setNewPassword(e.target.value);
    };

    const handleConfirmNewPasswordChange = (e: ChangeEvent<HTMLInputElement>) => {
        setConfirmNewPassword(e.target.value);
    };

    const handleSubmit = async (e: FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        setError("");
        setSuccess("");

        if (!name || !selectedFacultyId || !selectedProgrammeId || !semester) {
            setError("Please fill name, faculty, programme and semester.");
            return;
        }

        const isPasswordChangeRequested =
            oldPassword !== "" || newPassword !== "" || confirmNewPassword !== "";

        if (isPasswordChangeRequested) {
            if (!oldPassword || !newPassword || !confirmNewPassword) {
                setError("Please fill all password fields to change password.");
                return;
            }

            if (newPassword !== confirmNewPassword) {
                setError("New passwords do not match.");
                return;
            }
        }

        const semesterNumber = Number(semester);
        if (Number.isNaN(semesterNumber) || semesterNumber < 1) {
            setError("Semester must be a positive number.");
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
                "https://localhost:5001/api/settings",
                {
                    oldPassword: oldPassword,
                    newPassword: newPassword,
                    name: name,
                    semesterNumber: semesterNumber,
                    programmeId: selectedProgrammeId
                },
                {
                    headers: {
                        Authorization: `Bearer ${token}`,
                        "Content-Type": "application/json"
                    }
                }
            );

            setSuccess("Settings updated successfully.");
            setOldPassword("");
            setNewPassword("");
            setConfirmNewPassword("");

            navigate("/");
        } catch (err: unknown) {
            const axiosErr = err as AxiosError<unknown>;
            const data = axiosErr.response?.data as unknown;

            if (Array.isArray(data)) {
                setError(
                    data
                        .map((x: { description?: string }) => x.description ?? "")
                        .filter(Boolean)
                        .join(" | ")
                );
            } else if (data && typeof data === "object" && "errors" in data) {
                const errors = data.errors as Record<string, string[]>;
                const msg = Object.entries(errors)
                    .map(([field, messages]) => `${field}: ${messages.join(", ")}`)
                    .join(" | ");
                setError(msg);
            } else if (data && typeof data === "object" && "title" in data) {
                setError((data as { title: string }).title);
            } else {
                const errorMsg =
                    (data as { error?: string } | undefined)?.error ||
                    axiosErr.message ||
                    "Failed to update settings.";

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
                    <h5 className="mb-0">Profile & password settings</h5>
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

                            <h6 className="mb-3">Profile</h6>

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

                            <div className="mb-4">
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

                            <h6 className="mb-3">Password</h6>

                            <div className="mb-3">
                                <label className="form-label">Current password</label>
                                <input
                                    type="password"
                                    className="form-control"
                                    value={oldPassword}
                                    onChange={handleOldPasswordChange}
                                />
                            </div>

                            <div className="mb-3">
                                <label className="form-label">New password</label>
                                <input
                                    type="password"
                                    className="form-control"
                                    value={newPassword}
                                    onChange={handleNewPasswordChange}
                                />
                            </div>

                            <div className="mb-4">
                                <label className="form-label">Confirm new password</label>
                                <input
                                    type="password"
                                    className="form-control"
                                    value={confirmNewPassword}
                                    onChange={handleConfirmNewPasswordChange}
                                />
                            </div>

                            <button
                                type="submit"
                                className="btn btn-primary"
                                disabled={saving}
                            >
                                {saving ? "Saving..." : "Save settings"}
                            </button>
                        </form>
                    )}
                </div>
            </div>
        </div>
    );
}
