import { useState, type FormEvent } from "react";
import type { IScheduleCourse } from "./ScheduleDetails";
import { getMissingDataReasons } from "../../utils/courseMissingData";

type NoteType = "Normal" | "Warning";

interface ScheduleCourseProps extends IScheduleCourse {
  onUpdate: (courseId: string) => void;
  onSaveNote: (courseId: string, payload: { type: NoteType; value: string }) => Promise<void>;
}

export default function ScheduleCourseItem(props: ScheduleCourseProps) {
  const missingReasons = getMissingDataReasons({ terms: props.terms, ects: props.ects });
  const hasMissingData = missingReasons.length > 0;

  const [isNoteOpen, setIsNoteOpen] = useState(false);
  const [noteType, setNoteType] = useState<NoteType>("Normal");
  const [noteValue, setNoteValue] = useState(props.note ?? "");
  const [saving, setSaving] = useState(false);
  const [noteError, setNoteError] = useState("");

  const openNote = () => {
    setNoteError("");
    setNoteType("Normal");
    setNoteValue(props.note ?? "");
    setIsNoteOpen(true);
  };

  const closeNote = () => {
    if (!saving) setIsNoteOpen(false);
  };

  const handleSaveNote = async (e: FormEvent) => {
    e.preventDefault();
    setNoteError("");

    const value = noteValue.trim();
    if (!value) {
      setNoteError("Note value is required.");
      return;
    }

    try {
      setSaving(true);
      await props.onSaveNote(props.id, { type: noteType, value });
      setIsNoteOpen(false);
    } catch (err) {
      setNoteError(err instanceof Error ? err.message : "Failed to save note");
    } finally {
      setSaving(false);
    }
  };

  return (
    <>
      <li className="list-group-item d-flex justify-content-between align-items-center mb-3 p-2 border rounded bg-light">
        <div className="d-flex align-items-center gap-2">
          {hasMissingData && (
            <i
              className="bi bi-exclamation-circle-fill text-danger fs-4"
              title={missingReasons.join(", ")}
              aria-label={`Missing data: ${missingReasons.join(", ")}`}
              role="img"
            />
          )}
          <span>{props.name}</span>
        </div>

        <div className="d-flex align-items-center gap-2">
          <button type="button" onClick={openNote} className="btn btn-sm btn-outline-secondary" disabled={saving}>
            Add note
          </button>

          <button type="button" onClick={() => props.onUpdate(props.id)} className="btn btn-sm btn-primary" disabled={saving}>
            Remove
          </button>
        </div>
      </li>

      {isNoteOpen && (
        <>
          <div className="modal-backdrop show" onClick={closeNote} />

          <div className="modal show d-block" tabIndex={-1} role="dialog" aria-modal="true">
            <div className="modal-dialog" role="document">
              <form className="modal-content" onSubmit={handleSaveNote}>
                <div className="modal-header">
                  <h5 className="modal-title">Add note</h5>
                  <button type="button" className="btn-close" aria-label="Close" onClick={closeNote} disabled={saving} />
                </div>

                <div className="modal-body">
                  {noteError && <div className="alert alert-danger">{noteError}</div>}

                  <div className="mb-3">
                    <label className="form-label">Type</label>
                    <select
                      className="form-select"
                      value={noteType}
                      onChange={(e) => setNoteType(e.target.value as NoteType)}
                      disabled={saving}
                    >
                      <option value="Normal">Normal</option>
                      <option value="Warning">Warning</option>
                    </select>
                  </div>

                  <div className="mb-3">
                    <label className="form-label">Note</label>
                    <textarea
                      className="form-control"
                      rows={3}
                      value={noteValue}
                      onChange={(e) => setNoteValue(e.target.value)}
                      disabled={saving}
                      maxLength={255}
                      placeholder="Write note..."
                    />
                    <div className="form-text">{noteValue.length}/255</div>
                  </div>
                </div>

                <div className="modal-footer">
                  <button type="button" className="btn btn-outline-secondary" onClick={closeNote} disabled={saving}>
                    Cancel
                  </button>
                  <button type="submit" className="btn btn-primary" disabled={saving}>
                    {saving ? "Saving..." : "Save"}
                  </button>
                </div>
              </form>
            </div>
          </div>
        </>
      )}
    </>
  );
}
