import { useEffect, useState } from 'react';
import { API_URL } from './api/apiFetch';
import { formatTid } from './etiketter';

export default function PublikSida({ id }) {
  const [avgang, setAvgang] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    async function hamta() {
      try {
        // Vanlig fetch utan token: sidan är publik.
        const response = await fetch(`${API_URL}/api/public/departures/${encodeURIComponent(id)}`);
        if (response.status === 404) return setError('Avgången hittades inte');
        if (!response.ok) return setError('Kunde inte hämta avgången. Försök igen.');
        setAvgang(await response.json());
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
      <div className="public-head">
        <div className="brand">Din avgång · publik sida</div>
        <h2 style={{ margin: '4px 0 0' }}>{avgang ? avgang.rutt : 'Servicelogg'}</h2>
        {avgang && (
          <div className="who" style={{ fontSize: 13, color: 'var(--muted)' }}>
            Avgår {formatTid(avgang.avgangstid)} · {avgang.fartyg}
          </div>
        )}
      </div>
      <main>
        {loading && <p className="empty">Laddar…</p>}
        {error && <div className="errmsg" role="alert">{error}</div>}
        {avgang && (
          <>
            <div className="section-title">Meddelanden ombord</div>
            {avgang.meddelanden.length === 0 && (
              <div className="empty">Inga meddelanden för den här avgången</div>
            )}
            {avgang.meddelanden.map((m, i) => (
              <div key={i} className="msg">
                {/* Visas som vanlig text. React escapar HTML, så <script> körs aldrig (MB-6). */}
                <div className="msgtext">{m.text}</div>
                <div className="meta">{formatTid(m.publicerad)}</div>
              </div>
            ))}
            <div className="note">Sidan visar bara meddelanden. Ingen inloggning behövs.</div>
          </>
        )}
      </main>
    </>
  );
}
