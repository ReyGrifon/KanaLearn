const BASE_URL = 'https://localhost:7168';

export async function apiFetch<T>(path: string, options?: RequestInit): Promise<T> {
  const res = await fetch(`${BASE_URL}${path}`, {
    headers: { 'Content-Type': 'application/json' },
    ...options,
  });
  if (!res.ok) {
    throw new Error(`API error ${res.status}: ${await res.text()}`);
  }
  return res.json();
}
export function buildQuery(params: Record<string, string[]>): string {
    const search = new URLSearchParams();
    for (const [key, values] of Object.entries(params)) {
        for (const value of values) {
            search.append(key, value);
        }
    }
    return search.toString();
}