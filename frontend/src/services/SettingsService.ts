import api from '../api';

export interface Faculty {
  id: string;
  name: string;
}

export interface Programme {
  id: string;
  name: string;
  facultyId: string;
}

export interface UserSettings {
  name: string;
  semesterNumber: number;
  facultyId: string;
  programmeId: string;
}

export interface UpdateSettingsRequest {
  oldPassword: string;
  newPassword: string;
  name: string;
  semesterNumber: number;
  programmeId: string;
}

export async function getFaculties(): Promise<Faculty[]> {
  const res = await api.get<Faculty[]>('/faculties');
  return res.data;
}

export async function getProgrammes(facultyId: string): Promise<Programme[]> {
  const res = await api.get<Programme[]>('/programmes', { params: { facultyId } });
  return res.data;
}

export async function getUserSettings(): Promise<UserSettings> {
  const res = await api.get<UserSettings>('/settings');
  return res.data;
}

export async function updateUserSettings(payload: UpdateSettingsRequest): Promise<void> {
  await api.post('/settings', payload);
}

export async function deleteCurrentUser(): Promise<void> {
  await api.delete('/auth/delete');
}
