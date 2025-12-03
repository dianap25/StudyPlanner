import { useState, useEffect} from "react";
import { useParams, useNavigate} from "react-router-dom";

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
    const [rows, setRows] = useState<RequirementRow[]>([{ className: "", ects: 0 }]);
    const navigate = useNavigate();

    useEffect(() => {
        async function load() {
        if (!scheduleId) return;
        const res = await fetch(`/api/requirements/${scheduleId}`);
        if (res.ok) {
            const data: ScheduleResponse = await res.json();
            const mapped = data.requirements.map((r) => ({
                className: r.className ?? "",
                ects: r.ects ?? 0
            }));
            setRows(mapped);
        }
        }

        load();
    }, [scheduleId]);

    function addRow() {
        setRows([...rows, { className: "", ects: 0 }]);
    }

    function updateRow<K extends keyof RequirementRow>(index: number, field: K, value: RequirementRow[K])
    {
        const copy = [...rows];
        copy[index] = { ...copy[index], [field]: value };
        setRows(copy);
    }

    async function save() {
        await fetch(`/api/requirements/${scheduleId}`, {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                requirements: rows.map(r => ({
                    className: r.className,
                    ects: r.ects
                }))
            })
        });

        const res = await fetch(`/api/requirements/${scheduleId}`);
        if (res.ok) {
            const data: ScheduleResponse = await res.json();
            const mapped = data.requirements.map((r) => ({
            className: r.className ?? "",
            ects: r.ects ?? 0
            }));
            setRows(mapped);
        }
    }

    return (
        <div className="flex-container">
            <h1>Edit Semester Requirements</h1>

            <table>
                <thead>
                    <tr>
                        <th>Programme Class</th>
                        <th>ECTS</th>
                    </tr>
                </thead>
                <tbody>
                    {rows.map((r, i) => (
                        <tr key={i}>
                            <td>
                                <input
                                    value={r.className}
                                    onChange={(e) =>
                                        updateRow(i, "className", e.target.value)
                                    }
                                />
                            </td>
                            <td>
                                <input
                                    type="number"
                                    value={r.ects}
                                    onChange={(e) =>
                                        updateRow(i, "ects", Number(e.target.value))
                                    }
                                />
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
            <div className="button-container">
                <button onClick={addRow}>Add</button>
                <button onClick={save}>Save</button>
                <button onClick={() => navigate(`/schedule-details/${scheduleId}`)}>Back</button>
            </div>
        </div>
    );
}
