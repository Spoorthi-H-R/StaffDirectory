const API_BASE = import.meta.env.VITE_API_BASE || 'https://localhost:5001';

export async function apiFetch(path, method='GET', body=null, token=null) {
  const headers = { 'Content-Type': 'application/json' };
  if (token) headers['Authorization'] = 'Bearer ' + token;
  const res = await fetch(API_BASE + path, {
    method,
    headers,
    body: body ? JSON.stringify(body) : null
  });
  const data = await res.json().catch(()=>null);
  if (!res.ok) throw { status: res.status, data };
  return data;
}
export default API_BASE;
