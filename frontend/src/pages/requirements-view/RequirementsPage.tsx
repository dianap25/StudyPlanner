import { useState, useEffect} from "react";
import { useParams } from "react-router-dom";

interface RequirementRow {
  className: string;
  ects: number;
}

export function RequirementsPage() {
    const { scheduleId } = useParams<{ scheduleId: string }>();
    const [rows, setRows] = useState<RequirementRow[]>([{ className: "", ects: 0 }]);


    useEffect(() => {
        async function load() {
        if (!scheduleId) return;
        const res = await fetch(`/api/requirements/${scheduleId}`);
        if (res.ok) {
            const data = await res.json();
            const mapped = data.requirements.map((r: any) => ({
            className: r.class.name ?? "",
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

    function updateRow(index: number, field: string, value: any) {
        const copy = [...rows];
        copy[index] = { ...copy[index], [field]: value };
        setRows(copy);
    }

    async function save() {
        await fetch(`/api/requirements/${scheduleId}`, {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                id: scheduleId,
                requirements: rows.map(r => ({
                    class: { name: r.className },
                    ects: r.ects
                }))
            })
        });

        const res = await fetch(`/api/requirements/${scheduleId}`);
        if (res.ok) {
            const data = await res.json();
            const mapped = data.requirements.map((r: any) => ({
            className: r.class.name ?? "",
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
            </div>
        </div>
    );
}
