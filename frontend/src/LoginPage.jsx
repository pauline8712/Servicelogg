import { useState } from 'react';
import { apiFetch } from './api/apiFetch';
import { setToken } from './api/session';

export default function LoginPage({ onLoggedIn }) {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  async function handleSubmit(event) {
    event.preventDefault();
    setLoading(true);
    setError('');
    try {
      const response = await apiFetch('/api/auth/login', {
        method: 'POST',
        body: JSON.stringify({ email, password }),
      });
      if (!response.ok) {
        // Samma meddelande för fel e-post och fel lösenord,
        // så att ingen kan ta reda på vilka konton som finns.
        setError('Fel e-post eller lösenord.');
        return;
      }
      const data = await response.json();
      setToken(data.accessToken);
      onLoggedIn();
    } catch {
      setError('Kunde inte nå servern. Försök igen.');
    } finally {
      setLoading(false);
    }
  }

  return (
    <main>
      <h1>Servicelogg</h1>
      <form onSubmit={handleSubmit}>
        <label>
          E-post
          <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />
        </label>
        <label>
          Lösenord
          <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />
        </label>
        <button type="submit" disabled={loading}>
          {loading ? 'Loggar in…' : 'Logga in'}
        </button>
        {error && <p role="alert">{error}</p>}
      </form>
    </main>
  );
}
