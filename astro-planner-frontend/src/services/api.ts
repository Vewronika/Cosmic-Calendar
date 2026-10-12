import { APP_CONFIG } from '@/services/config';

interface ApiOptions extends RequestInit {
  body?: any;
}

export async function apiFetch<T>(endpoint: string, options: ApiOptions = {}): Promise<T> {
  const token = localStorage.getItem('token');

  const headers: HeadersInit = {
    ...options.headers,
    'Content-Type': 'application/json',
    ...(token ? { 'Authorization': `Bearer ${token}` } : {}),
  };

  const config: RequestInit = {
    ...options,
    headers,
    body: options.body ? JSON.stringify(options.body) : undefined,
  };

  const response = await fetch(`${APP_CONFIG.API.BASE_URL}${endpoint}`, config);

  if (!response.ok) {
    const errorText = await response.text().catch(() => '');
    let errorMessage = `Network Error: ${response.status}`;
    
    try {
      const errorData = JSON.parse(errorText);
      errorMessage = errorData?.detail || errorData?.title || errorMessage;
    } catch {
      if (errorText && errorText.length < 100) errorMessage = errorText;
    }
    
    throw new Error(errorMessage);
  }

  if (response.status === 204) {
    return null as T; 
  }

  const contentType = response.headers.get('content-type');
  if (contentType && contentType.includes('application/json')) {
    return response.json();
  }

  return null as T;
}
