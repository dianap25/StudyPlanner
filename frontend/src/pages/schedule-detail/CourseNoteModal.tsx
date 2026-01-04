import type { FormEvent } from "react";
import type { NoteType } from "../../services/NoteService";

type Props = {
    open: boolean;
    saving: boolean;
    error: string;

    savedHasNote: boolean;

    draftType: NoteType;
    draftValue: string;

    onChangeType: (t: NoteType) => void;
    onChangeValue: (v: string) => void;

    onClose: () => void;
    onSave: () => Promise<void>;
    onDelete: () => Promise<void>;
};

export default function CourseNoteModal(props: Props) {
    if (!props.open) return null;

    const handleSubmit = (e: FormEvent) => {
        e.preventDefault();
        void props.onSave();
    };

    return (
        <>
            <div className="modal-backdrop show" onClick={props.onClose} />

            <div className="modal show d-block" tabIndex={-1} role="dialog" aria-modal="true">
                <div className="modal-dialog" role="document">
                    <form className="modal-content" onSubmit={handleSubmit}>
                        <div className="modal-header">
                            <h5 className="modal-title">Your note</h5>
                            <button
                                type="button"
                                className="btn-close"
                                aria-label="Close"
                                onClick={props.onClose}
                                disabled={props.saving}
                            />
                        </div>

                        <div className="modal-body">
                            {props.error && <div className="alert alert-danger">{props.error}</div>}

                            <div className="mb-3">
                                <label className="form-label">Type</label>
                                <select
                                    className="form-select"
                                    value={props.draftType}
                                    onChange={(e) => props.onChangeType(e.target.value as NoteType)}
                                    disabled={props.saving}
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
                                    value={props.draftValue}
                                    onChange={(e) => props.onChangeValue(e.target.value)}
                                    disabled={props.saving}
                                    maxLength={255}
                                    placeholder="Write note..."
                                />
                                <div className="form-text">{props.draftValue.length}/255</div>
                            </div>
                        </div>

                        <div className="modal-footer">
                            <button
                                type="button"
                                className="btn btn-outline-danger me-auto"
                                onClick={() => void props.onDelete()}
                                disabled={props.saving || !props.savedHasNote}
                                title={!props.savedHasNote ? "No note to delete" : "Delete note"}
                            >
                                <i className="bi bi-trash me-2" />
                                Delete
                            </button>

                            <button
                                type="button"
                                className="btn btn-outline-secondary"
                                onClick={props.onClose}
                                disabled={props.saving}
                            >
                                Cancel
                            </button>

                            <button type="submit" className="btn btn-primary" disabled={props.saving}>
                                {props.saving ? "Saving..." : "Save"}
                            </button>
                        </div>
                    </form>
                </div>
            </div>
        </>
    );
}
