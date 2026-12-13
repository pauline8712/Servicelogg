import { useState } from 'react';
import { apiFetch, setOnUnauthorized } from './api/apiFetch';
import { clearToken } from './api/session';
import LoginPage from './LoginPage';

const ROLLNAMN = {
  Besattning: 'Besättning',
  Hamnpersonal: 'Hamnpersonal',
  Skiftledare: 'Skiftledare',
  Ruttansvarig: 'Ruttansvarig',
};

export default function App() {
  const [me, setMe] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  // Vid 401 (t.ex. token har gått ut) visas inloggningen igen.
  setOnUnauthorized(() => setMe(null));

  async function handleLoggedIn() {
    setLoading(true);
    setError('');
    try {
      const response = await apiFetch('/api/me');
      if (!response.ok) {
        setError('Kunde inte hämta dina uppgifter.');
        return;
      }
      setMe(await response.json());
    } catch {
      setError('Kunde inte nå servern. Försök igen.');
    } finally {
      setLoading(false);
    }
  }

  // US-1.4: token kastas bort, och inloggningen visas igen.
  function handleLogout() {
    clearToken();
    setMe(null);
  }

  if (loading) return <p>Laddar…</p>;

  if (!me) {
    return (
      <>
        <LoginPage onLoggedIn={handleLoggedIn} />
        {error && <p role="alert">{error}</p>}
      </>
    );
  }

  return (
    <main>
      <p>
        Inloggad som {me.namn} ({ROLLNAMN[me.roll] ?? me.roll})
      </p>
      <button onClick={handleLogout}>Logga ut</button>
      {/* Problemlistan läggs till i US-3.1 */}
    </main>
  );
}
