import { useEffect, useState } from 'react';
import { API_URL, apiFetch } from './api/apiFetch';
import { formatTid } from './etiketter';

export default function Passagerarmeddelanden({ onTillbaka, onLogout }) {
  const [avgang, setAvgang] = useState(null);
  const [meddelanden, setMeddelanden] = useState([]);
  const [text, setText] = useState('');
  const [loading, setLoading] = useState(true);
  const [sparar, setSparar] = useState(false);
  const [error, setError] = useState('');
  const [toast, setToast] = useState('');

  async function hamtaMeddelanden(avgangId) {
    const response = await fetch(`${API_URL}/api/public/departures/${avgangId}`);
    if (response.ok) setMeddelanden((await response.json()).meddelanden);
  }

  useEffect(() => {
    async function hamta() {
      try {
        const response = await apiFetch('/api/departures/current');
        if (!response.ok) return setError('Det finns ingen aktuell avgång för ditt fartyg.');
        const a = await response.json();
        setAvgang(a);
        await hamtaMeddelanden(a.id);
      } catch {
        setError('Kunde inte nå servern.');
      } finally {
        setLoading(false);
      }
    }
    hamta();
  }, []);

  async function publicera() {
    if (!text.trim()) return setError('Skriv ett meddelande');
    if (text.trim().length > 200) return setError('Meddelandet får vara högst 200 tecken');
    setSparar(true);
    setError('');
    setToast('');
    try {
      const response = await apiFetch(`/api/departures/${avgang.id}/messages`, {
        method: 'POST',
        body: JSON.stringify({ text }),
      });
      if (!response.ok) {
        const body = await response.json().catch(() => null);
        return setError(body?.detail ?? 'Kunde inte publicera. Försök igen.');
      }
      setText('');
      setToast('Meddelandet är publicerat.');
      await hamtaMeddelanden(avgang.id);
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
          <button className="link" onClick={onTillbaka}>‹ Tillbaka</button>
          <button className="link" onClick={onLogout}>Logga ut</button>
        </div>
        <h2 style={{ marginTop: 8 }}>Passagerarmeddelanden</h2>
      </header>
      <main>
        {loading && <p className="empty">Laddar…</p>}
        {avgang && (
          <>
            <div className="note">
              Avgång: {avgang.fartyg}, {formatTid(avgang.avgangstid)}. Meddelanden syns för alla på avgångens publika sida.
            </div>
            <div className={error ? 'field err' : 'field'}>
              <label htmlFor="meddelande">Nytt meddelande</label>
              <textarea id="meddelande" value={text} onChange={(e) => setText(e.target.value)}
                placeholder="T.ex. Restaurangen öppnar 30 minuter senare." />
              <div className={text.trim().length > 200 ? 'counter over' : 'counter'}>{text.trim().length} / 200</div>
            </div>
          </>
        )}
        {error && <div className="errmsg" role="alert">{error}</div>}
        {avgang && (
          <>
            <button className="primary" onClick={publicera} disabled={sparar}>
              {sparar ? 'Publicerar…' : 'Publicera'}
            </button>
            {toast && <div className="toast">{toast}</div>}
            <div className="section-title">Publicerade ({meddelanden.length})</div>
            {meddelanden.length === 0 && <div className="empty">Inga meddelanden</div>}
            {meddelanden.map((m, i) => (
              <div key={i} className="card">
                <div className="msgtext">{m.text}</div>
                <div className="meta">{formatTid(m.publicerad)}</div>
              </div>
            ))}
            <a href={`?avgang=${avgang.id}`} target="_blank" rel="noreferrer">Visa publik sida ›</a>
          </>
        )}
      </main>
    </>
  );
}
