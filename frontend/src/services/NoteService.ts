import api from '../api';
import { useEffect, useState } from "react";

export type NoteType = "Normal" | "Warning";

function toNoteType(v?: string | null): NoteType {
  return v === "Warning" ? "Warning" : "Normal";
}

function hasBackendNoteType(v?: string | null): boolean {
  return typeof v === "string" && v.trim().length > 0;
}

interface Params {
  scheduleId: number;
  courseId: string;
  backendNoteType?: string | null;
  onSave: (courseId: string, payload: { type: NoteType; value: string }) => Promise<void>;
  onDelete: (courseId: string) => Promise<void>;
}

export function useCourseNote({
  scheduleId,
  courseId,
  backendNoteType,
  onSave,
  onDelete,
}: Params) {
  const [savedHasNote, setSavedHasNote] = useState(hasBackendNoteType(backendNoteType));
  const [savedType, setSavedType] = useState<NoteType>(toNoteType(backendNoteType));

  const [draftType, setDraftType] = useState<NoteType>("Normal");
  const [draftValue, setDraftValue] = useState("");

  const [open, setOpen] = useState(false);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    setSavedHasNote(hasBackendNoteType(backendNoteType));
    setSavedType(toNoteType(backendNoteType));
  }, [backendNoteType]);

  const openNote = async () => {
    setError("");
    setSaving(true);
    setOpen(true);

    try {
      const note = await NoteService.getOrCreateNote(scheduleId, courseId);
      setDraftType(note.type === "Warning" ? "Warning" : "Normal");
      setDraftValue(note.value ?? "");
    } catch (e) {
      setError(e instanceof Error ? e.message : "Failed to load note");
    } finally {
      setSaving(false);
    }
  };

  const closeNote = () => !saving && setOpen(false);

  const saveNote = async () => {
    if (!draftValue.trim()) {
      setError("Note value is required.");
      return;
    }

    try {
      setSaving(true);
      await onSave(courseId, { type: draftType, value: draftValue.trim() });

      setSavedHasNote(true);
      setSavedType(draftType);
      setOpen(false);
    } catch (e) {
      setError(e instanceof Error ? e.message : "Failed to save note");
    } finally {
      setSaving(false);
    }
  };

  const deleteNote = async () => {
    try {
      setSaving(true);
      await onDelete(courseId);

      setSavedHasNote(false);
      setSavedType("Normal");
      setDraftType("Normal");
      setDraftValue("");
      setOpen(false);
    } catch (e) {
      setError(e instanceof Error ? e.message : "Failed to delete note");
    } finally {
      setSaving(false);
    }
  };

  return {
    savedHasNote,
    savedType,
    draftType,
    draftValue,
    open,
    saving,
    error,

    setDraftType,
    setDraftValue,

    openNote,
    closeNote,
    saveNote,
    deleteNote,
  };
}


export interface UpsertCourseNoteRequest {
  type: NoteType;
  value: string;
}

export interface UpsertCourseNoteResponse {
  noteId: number;
}

export interface NoteDto {
  id: number;
  type: NoteType;
  value: string;
}

export class NoteService {
  static async upsertCourseNote(
    scheduleId: number,
    courseId: string,
    payload: UpsertCourseNoteRequest
  ): Promise<UpsertCourseNoteResponse> {
    const res = await api.put<UpsertCourseNoteResponse>(
      `/schedules/${scheduleId}/courses/${courseId}/add-note`,
      payload
    );
    return res.data;
  }

  static async getOrCreateNote(
    scheduleId: number,
    courseId: string
  ): Promise<NoteDto> {
    const res = await api.get<NoteDto>(
      `/schedules/${scheduleId}/courses/${encodeURIComponent(courseId)}/note`
    );
    return res.data;
  }

  static async deleteCourseNote(scheduleId: number, courseId: string): Promise<void> {
    await api.delete(
      `/schedules/${scheduleId}/courses/${encodeURIComponent(courseId)}/note`
    );
  }
}