import { useState } from 'react';
import { apiFetch, setOnUnauthorized } from './api/apiFetch';
import { clearToken } from './api/session';
import LoginPage from './LoginPage';
import ProblemList from './ProblemList';
import ProblemDetail from './ProblemDetail';
import NyttProblem from './NyttProblem';
import Overlamning from './Overlamning';
import SenasteOverlamning from './SenasteOverlamning';
import Passagerarmeddelanden from './Passagerarmeddelanden';
import { ROLL } from './etiketter';

export default function App() {
  const [me, setMe] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [valtId, setValtId] = useState(null);
  const [toast, setToast] = useState('');
  const [nytt, setNytt] = useState(false);
  const [overlamning, setOverlamning] = useState(false);
  const [meddelandeVy, setMeddelandeVy] = useState(false);
  const [andraProblem, setAndraProblem] = useState(null);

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
    setNytt(false);
    setOverlamning(false);
    setMeddelandeVy(false);
    setAndraProblem(null);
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

  if (andraProblem) {
    return (
      <NyttProblem
        befintlig={andraProblem}
        ombord={me.fartygId != null}
        onSparat={() => setAndraProblem(null)}
        onAvbryt={() => setAndraProblem(null)}
        onLogout={handleLogout}
      />
    );
  }

  if (meddelandeVy) {
    return <Passagerarmeddelanden onTillbaka={() => setMeddelandeVy(false)} onLogout={handleLogout} />;
  }

  if (overlamning) {
    return (
      <Overlamning
        onSparat={() => {
          setOverlamning(false);
          setToast('Överlämningen är sparad och avgången är avslutad. Öppna problem följer med fartyget.');
        }}
        onAvbryt={() => setOverlamning(false)}
        onLogout={handleLogout}
      />
    );
  }

  if (nytt) {
    return (
      <NyttProblem
        ombord={me.fartygId != null}
        onSparat={() => { setNytt(false); setToast('Problemet är sparat.'); }}
        onAvbryt={() => setNytt(false)}
        onLogout={handleLogout}
      />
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
        onAndra={setAndraProblem}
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
        {me.roll === 'Skiftledare' && me.fartygId != null && <SenasteOverlamning key={toast} />}
        {me.roll === 'Ruttansvarig' ? (
          <div className="note">Du har läsbehörighet. Du kan inte logga, ändra eller stänga problem.</div>
        ) : (
          <button className="primary" onClick={() => { setToast(''); setNytt(true); }}>+ Nytt problem</button>
        )}
        {me.roll === 'Skiftledare' && me.fartygId != null && (
          <button onClick={() => { setToast(''); setOverlamning(true); }}>Skriv överlämning</button>
        )}
        {me.roll === 'Skiftledare' && me.fartygId != null && (
          <button onClick={() => { setToast(''); setMeddelandeVy(true); }}>Passagerarmeddelanden</button>
        )}
        <ProblemList
          visaVar={me.roll === 'Ruttansvarig'}
          onSelect={(id) => { setToast(''); setValtId(id); }}
        />
      </main>
    </>
  );
}
