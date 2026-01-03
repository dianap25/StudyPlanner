import { useEffect, useState, type FormEvent } from "react";
import type { IScheduleCourse } from "./ScheduleDetails";
import { getMissingDataReasons } from "../../utils/courseMissingData";
import { NoteService } from "../../services/ScheduleService";

type NoteType = "Normal" | "Warning";

interface ScheduleCourseProps extends IScheduleCourse {
  scheduleId: number;
  onUpdate: (courseId: string) => void;
  onSaveNote: (courseId: string, payload: { type: NoteType; value: string }) => Promise<void>;
  onDeleteNote: (courseId: string) => Promise<void>;
}

function toNoteType(noteTypeFromBackend: string | undefined | null): NoteType {
  return noteTypeFromBackend === "Warning" ? "Warning" : "Normal";
}

function buildNoteButtonUi(hasNoteType: boolean, type: NoteType) {
  if (!hasNoteType) {
    return {
      text: "Add note",
      btnClass: "btn btn-sm btn-outline-secondary",
      iconClass: "bi bi-plus-circle",
    };
  }

  if (type === "Warning") {
    return {
      text: "Note",
      btnClass: "btn btn-sm btn-outline-warning",
      iconClass: "bi bi-exclamation-triangle-fill",
    };
  }

  return {
    text: "Note",
    btnClass: "btn btn-sm btn-outline-success",
    iconClass: "bi bi-check-circle-fill",
  };
}

export default function ScheduleCourseItem(props: ScheduleCourseProps) {
  const missingReasons = getMissingDataReasons({ terms: props.terms, ects: props.ects });
  const hasMissingData = missingReasons.length > 0;

  // ✅ local UI state (so button updates immediately after save/delete)
  const [hasNoteType, setHasNoteType] = useState<boolean>(
    typeof props.noteType === "string" && props.noteType.trim().length > 0
  );

  const [noteType, setNoteType] = useState<NoteType>(toNoteType(props.noteType));
  const [noteValue, setNoteValue] = useState<string>("");

  const [isNoteOpen, setIsNoteOpen] = useState(false);
  const [saving, setSaving] = useState(false);
  const [noteError, setNoteError] = useState("");

  // ✅ keep in sync when parent refetches schedule
  useEffect(() => {
    const exists = typeof props.noteType === "string" && props.noteType.trim().length > 0;
    setHasNoteType(exists);
    setNoteType(toNoteType(props.noteType));
  }, [props.noteType]);

  const noteBtn = buildNoteButtonUi(hasNoteType, noteType);

  const openNote = async () => {
    setNoteError("");
    setSaving(true);
    setIsNoteOpen(true);

    try {
      const note = await NoteService.getOrCreateNote(props.scheduleId, props.id);

      setNoteType(note.type === "Warning" ? "Warning" : "Normal");
      setNoteValue(note.value ?? "");

      // ✅ now we know note exists (even if it was just created)
      setHasNoteType(true);
    } catch (err: unknown) {
      setNoteError(err instanceof Error ? err.message : "Failed to load note");
    } finally {
      setSaving(false);
    }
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

      // ✅ optimistic UI update
      setNoteValue(value);
      setHasNoteType(true);

      setIsNoteOpen(false);
    } catch (err: unknown) {
      setNoteError(err instanceof Error ? err.message : "Failed to save note");
    } finally {
      setSaving(false);
    }
  };

  const handleDeleteNote = async () => {
    setNoteError("");

    try {
      setSaving(true);
      await props.onDeleteNote(props.id);

      // ✅ optimistic UI update
      setHasNoteType(false);
      setNoteType("Normal");
      setNoteValue("");

      setIsNoteOpen(false);
    } catch (err: unknown) {
      setNoteError(err instanceof Error ? err.message : "Failed to delete note");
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
          <button
            type="button"
            onClick={openNote}
            className={noteBtn.btnClass}
            disabled={saving}
            title={hasNoteType ? `Type: ${noteType}` : "No note"}
          >
            <i className={`${noteBtn.iconClass} me-2`} />
            {noteBtn.text}
          </button>

          <button
            type="button"
            onClick={() => props.onUpdate(props.id)}
            className="btn btn-sm btn-primary"
            disabled={saving}
          >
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
                  <h5 className="modal-title">Your note</h5>
                  <button
                    type="button"
                    className="btn-close"
                    aria-label="Close"
                    onClick={closeNote}
                    disabled={saving}
                  />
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
                  <button
                    type="button"
                    className="btn btn-outline-danger me-auto"
                    onClick={handleDeleteNote}
                    disabled={saving || !hasNoteType}
                    title={!hasNoteType ? "No note to delete" : "Delete note"}
                  >
                    <i className="bi bi-trash me-2" />
                    Delete
                  </button>

                  <button
                    type="button"
                    className="btn btn-outline-secondary"
                    onClick={closeNote}
                    disabled={saving}
                  >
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
