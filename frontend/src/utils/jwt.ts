export function isJwtValid(token: string): boolean {
  try {
    const parts = token.split(".");
    if (parts.length !== 3) {
      return false;
    }

    const payload = JSON.parse(atob(parts[1])) as { exp?: number };

    if (!payload.exp) {
      return false;
    }

    const now = Math.floor(Date.now() / 1000);
    return payload.exp > now;
  } catch {
    return false;
  }
}

export function decodeJwtPayload<T = unknown>(token: string): T | null {
  try {
    const parts = token.split(".");
    if (parts.length !== 3) {
      return null;
    }

    return JSON.parse(atob(parts[1])) as T;
  } catch {
    return null;
  }
}

type JwtPayloadWithRoles = {
  exp?: number;
  role?: string | string[];
  "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"?: string | string[];
};

export function getJwtRoles(token: string): string[] {
  const payload = decodeJwtPayload<JwtPayloadWithRoles>(token);
  if (!payload) return [];

  const roles =
    payload.role ??
    payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] ??
    [];

  return Array.isArray(roles) ? roles : [roles];
}

export function hasRole(token: string, role: string): boolean {
  return getJwtRoles(token).includes(role);
}
