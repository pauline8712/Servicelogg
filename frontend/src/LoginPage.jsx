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
    <>
      <header className="bar">
        <h2>Servicelogg</h2>
        <div className="who">Logga in med ditt jobbkonto</div>
      </header>
      <main>
        <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: 12 }}>
          <div>
            <label htmlFor="email">E-post</label>
            <input id="email" type="email" placeholder="namn@foretag.se" value={email}
              onChange={(e) => setEmail(e.target.value)} required />
          </div>
          <div>
            <label htmlFor="password">Lösenord</label>
            <input id="password" type="password" value={password}
              onChange={(e) => setPassword(e.target.value)} required />
          </div>
          {error && <div className="errmsg" role="alert">{error}</div>}
          <button type="submit" className="primary" disabled={loading}>
            {loading ? 'Loggar in…' : 'Logga in'}
          </button>
        </form>
      </main>
    </>
  );
}
