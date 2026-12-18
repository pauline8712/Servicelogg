import { useEffect, useState } from 'react';
import { apiFetch } from './api/apiFetch';
import { SVARIGHETSGRAD } from './etiketter';

export default function Overlamning({ onSparat, onAvbryt, onLogout }) {
  const [problem, setProblem] = useState([]);
  const [loading, setLoading] = useState(true);
  const [text, setText] = useState('');
  const [sparar, setSparar] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    async function hamta() {
      try {
        const response = await apiFetch('/api/problems?status=open');
        if (response.ok) setProblem(await response.json());
        else setError('Kunde inte hämta de öppna problemen.');
      } catch {
        setError('Kunde inte nå servern.');
      } finally {
        setLoading(false);
      }
    }
    hamta();
  }, []);

  async function spara() {
    if (!text.trim()) return setError('Skriv en kommentar till nästa skift');
    setSparar(true);
    setError('');
    try {
      const response = await apiFetch('/api/handovers', { method: 'POST', body: JSON.stringify({ text }) });
      if (response.ok) {
        onSparat();
        return;
      }
      // Texten finns kvar om sparandet misslyckas (UC-4 5a).
      const body = await response.json().catch(() => null);
      setError(body?.detail ?? 'Kunde inte spara överlämningen. Försök igen.');
    } catch {
      setError('Kunde inte nå servern. Texten finns kvar. Försök igen.');
    } finally {
      setSparar(false);
    }
  }

  return (
    <>
      <header className="bar">
        <div className="top">
          <button className="link" onClick={onAvbryt}>‹ Tillbaka</button>
          <button className="link" onClick={onLogout}>Logga ut</button>
        </div>
        <h2 style={{ marginTop: 8 }}>Överlämning</h2>
      </header>
      <main>
        <div className="note">Avgången avslutas när överlämningen sparas.</div>
        {loading ? (
          <p className="empty">Laddar…</p>
        ) : (
          <>
            <div className="section-title">{problem.length} öppna problem följer med fartyget</div>
            {problem.length === 0 && <div className="empty">Inga öppna problem</div>}
            {problem.map((p) => (
              <div key={p.id} className="card">
                <div className="head">
                  <div className="title">{p.plats}</div>
                  <span className={`badge b-${p.svarighetsgrad}`}>{SVARIGHETSGRAD[p.svarighetsgrad]}</span>
                </div>
                <div className="meta">{p.beskrivning}</div>
              </div>
            ))}
          </>
        )}
        <div className={error ? 'field err' : 'field'}>
          <label htmlFor="kommentar">Kommentar till nästa skift</label>
          <textarea id="kommentar" maxLength={2000} value={text} onChange={(e) => setText(e.target.value)}
            placeholder="Vad behöver nästa skiftledare veta?" />
        </div>
        {error && <div className="errmsg" role="alert">{error}</div>}
        <button className="primary" onClick={spara} disabled={sparar}>
          {sparar ? 'Sparar…' : 'Spara överlämning'}
        </button>
      </main>
    </>
  );
}
