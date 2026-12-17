import { useState } from 'react';
import { apiFetch, setOnUnauthorized } from './api/apiFetch';
import { clearToken } from './api/session';
import LoginPage from './LoginPage';
import ProblemList from './ProblemList';
import ProblemDetail from './ProblemDetail';
import { ROLL } from './etiketter';

export default function App() {
  const [me, setMe] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [valtId, setValtId] = useState(null);
  const [toast, setToast] = useState('');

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
    setValtId(null);
    setToast('');
  }

  if (loading) return <p>Laddar…</p>;

  if (!me) {
    return (
      <>
        <LoginPage onLoggedIn={handleLoggedIn} />
        {error && <p className="errmsg" role="alert">{error}</p>}
      </>
    );
  }

  if (valtId) {
    return (
      <ProblemDetail
        id={valtId}
        roll={me.roll}
        onBack={() => setValtId(null)}
        onLogout={handleLogout}
        onStangt={(text) => { setToast(text); setValtId(null); }}
      />
    );
  }

  return (
    <>
      <header className="bar">
        <div className="top">
          <h2>{me.roll === 'Ruttansvarig' ? 'Alla öppna problem' : 'Öppna problem'}</h2>
          <button className="link" onClick={handleLogout}>Logga ut</button>
        </div>
        <div className="who">{me.namn} · {ROLL[me.roll] ?? me.roll}</div>
      </header>
      <main>
        {toast && <div className="toast">{toast}</div>}
        <ProblemList
          visaVar={me.roll === 'Ruttansvarig'}
          onSelect={(id) => { setToast(''); setValtId(id); }}
        />
      </main>
    </>
  );
}
