import { useState } from "react";

export function RequirementsPage() {
    const [rows, setRows] = useState([{ className: "", ects: 0 }]);

    function addRow() {
        setRows([...rows, { className: "", ects: 0 }]);
    }

    function updateRow(index: number, field: string, value: any) {
        const copy = [...rows];
        copy[index] = { ...copy[index], [field]: value };
        setRows(copy);
    }

    async function save() {
        await fetch("/api/requirements", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ rows })
        });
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
