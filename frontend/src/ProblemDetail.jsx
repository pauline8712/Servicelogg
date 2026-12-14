import { useEffect, useState } from 'react';
import { apiFetch } from './api/apiFetch';
import { KATEGORI, STATUS, SVARIGHETSGRAD, formatTid } from './etiketter';

export default function ProblemDetail({ id, onBack, onLogout }) {
  const [p, setP] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    async function hamta() {
      try {
        const response = await apiFetch(`/api/problems/${id}`);
        if (response.status === 404) {
          setError('Problemet hittades inte.');
          return;
        }
        if (!response.ok) {
          setError('Kunde inte hämta problemet. Försök igen.');
          return;
        }
        setP(await response.json());
      } catch {
        setError('Kunde inte nå servern. Försök igen.');
      } finally {
        setLoading(false);
      }
    }
    hamta();
  }, [id]);

  return (
    <>
      <header className="bar">
        <div className="top">
          <button className="link" onClick={onBack}>‹ Tillbaka</button>
          <button className="link" onClick={onLogout}>Logga ut</button>
        </div>
        <h2 style={{ marginTop: 8 }}>{p ? p.plats : 'Problem'}</h2>
      </header>
      <main>
        {loading && <p className="empty">Laddar…</p>}
        {error && <div className="errmsg" role="alert">{error}</div>}
        {p && (
          <>
            <dl>
              <dt>Svårighetsgrad</dt>
              <dd><span className={`badge b-${p.svarighetsgrad}`}>{SVARIGHETSGRAD[p.svarighetsgrad]}</span></dd>
              <dt>Kategori</dt><dd>{KATEGORI[p.kategori]}</dd>
              <dt>Plats</dt><dd>{p.plats}</dd>
              <dt>Beskrivning</dt><dd>{p.beskrivning}</dd>
              <dt>{p.avgangstid ? 'Avgång' : 'Terminal'}</dt>
              <dd>{p.var}{p.avgangstid && `, ${formatTid(p.avgangstid)}`}</dd>
              <dt>Status</dt><dd>{STATUS[p.status]}</dd>
              <dt>Loggat av</dt><dd>{p.skapadAv}, {formatTid(p.skapad)}</dd>
            </dl>
            {p.stangd && (
              <>
                <div className="section-title">Stängt</div>
                <dl>
                  <dt>Vad som gjordes</dt><dd>{p.vadSomGjordes}</dd>
                  <dt>Stängt av</dt><dd>{p.stangdAv}, {formatTid(p.stangd)}</dd>
                </dl>
              </>
            )}
          </>
        )}
      </main>
    </>
  );
}
