import type { IScheduleCourse } from "./ScheduleDetails";
import { getMissingDataReasons } from "../../utils/courseMissingData";
import { useCourseNote, type NoteType } from "../../services/NoteService";
import CourseNoteModal from "./CourseNoteModal";

interface ScheduleCourseProps extends IScheduleCourse {
  scheduleId: number;
  onUpdate: (courseId: string) => void;
  onSaveNote: (courseId: string, payload: { type: NoteType; value: string }) => Promise<void>;
  onDeleteNote: (courseId: string) => Promise<void>;
}

function buildNoteButtonUi(hasNote: boolean, type: NoteType) {
  if (!hasNote) return { text: "Add note", btnClass: "btn btn-sm btn-outline-secondary", iconClass: "bi bi-plus-circle" };
  if (type === "Warning") return { text: "Note", btnClass: "btn btn-sm btn-outline-warning", iconClass: "bi bi-exclamation-triangle-fill" };
  return { text: "Note", btnClass: "btn btn-sm btn-outline-success", iconClass: "bi bi-check-circle-fill" };
}

export default function ScheduleCourseItem(props: ScheduleCourseProps) {
  const missingReasons = getMissingDataReasons({ terms: props.terms, ects: props.ects });

  const note = useCourseNote({
    scheduleId: props.scheduleId,
    courseId: props.id,
    backendNoteType: props.noteType,
    onSave: props.onSaveNote,
    onDelete: props.onDeleteNote,
  });

  const noteBtn = buildNoteButtonUi(note.savedHasNote, note.savedType);

  return (
    <>
      <li className="list-group-item d-flex justify-content-between align-items-center mb-3 p-2 border rounded bg-light">
        <div className="d-flex align-items-center gap-2">
          {missingReasons.length > 0 && (
            <i className="bi bi-exclamation-circle-fill text-danger fs-4" title={missingReasons.join(", ")} />
          )}
          <span>{props.name}</span>
        </div>

        <div className="d-flex align-items-center gap-2">
          <button type="button" onClick={note.openNote} className={noteBtn.btnClass} disabled={note.saving}>
            <i className={`${noteBtn.iconClass} me-2`} />
            {noteBtn.text}
          </button>

          <button
            type="button"
            onClick={() => props.onUpdate(props.id)}
            className="btn btn-sm btn-primary"
            disabled={note.saving}
          >
            Remove
          </button>
        </div>
      </li>

      <CourseNoteModal
        open={note.open}
        saving={note.saving}
        error={note.error}
        savedHasNote={note.savedHasNote}
        draftType={note.draftType}
        draftValue={note.draftValue}
        onChangeType={note.setDraftType}
        onChangeValue={note.setDraftValue}
        onClose={note.closeNote}
        onSave={note.saveNote}
        onDelete={note.deleteNote}
      />
    </>
  );
}
