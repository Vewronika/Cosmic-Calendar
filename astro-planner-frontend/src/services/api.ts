import { APP_CONFIG } from '@/services/config';

type ApiOptions = Omit<RequestInit, 'body'> & {
  body?: unknown;
};

function getProblemDetailsMessage(value: unknown): string | null {
  if (typeof value !== 'object' || value === null) {
    return null;
  }

  const problem = value as { detail?: unknown; title?: unknown };

  if (typeof problem.detail === 'string' && problem.detail.length > 0) {
    return problem.detail;
  }

  if (typeof problem.title === 'string' && problem.title.length > 0) {
    return problem.title;
  }

  return null;
}

export async function apiFetch<T>(
  endpoint: string,
  options: ApiOptions = {}
): Promise<T> {
  const { body, headers: initialHeaders, ...requestOptions } = options;

  const headers = new Headers(initialHeaders);
  const token = localStorage.getItem('token');

  headers.set('Accept', 'application/json');

  if (token && !headers.has('Authorization')) {
    headers.set('Authorization', `Bearer ${token}`);
  }

  if (body !== undefined && body !== null) {
    headers.set('Content-Type', 'application/json');
  }

  const response = await fetch(
    `${APP_CONFIG.API.BASE_URL}${endpoint}`,
    {
      ...requestOptions,
      headers,
      body:
        body === undefined || body === null
          ? undefined
          : JSON.stringify(body),
    }
  );

  if (!response.ok) {
    const errorData: unknown = await response.json().catch(() => null);
    const message =
      getProblemDetailsMessage(errorData) ??
      `Request failed: ${response.status}`;

    throw new Error(message);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return response.json() as Promise<T>;
}
