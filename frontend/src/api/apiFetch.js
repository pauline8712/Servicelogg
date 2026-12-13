import { clearToken, getToken } from './session';

// Lokalt körs API:t på port 5134. På Render sätts VITE_API_URL till den riktiga adressen.
export const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5134';

// App.jsx registrerar vad som ska hända vid 401 (visa inloggningen igen).
let onUnauthorized = () => {};
export function setOnUnauthorized(callback) {
  onUnauthorized = callback;
}

// Alla anrop till API:t går genom den här funktionen.
// Den lägger på token som Bearer och hanterar 401 på ett ställe.
export async function apiFetch(path, options = {}) {
  const headers = { 'Content-Type': 'application/json', ...options.headers };
  const token = getToken();
  if (token) headers.Authorization = `Bearer ${token}`;

  const response = await fetch(`${API_URL}${path}`, { ...options, headers });

  if (response.status === 401) {
    clearToken();
    onUnauthorized();
  }
  return response;
}
