import { useEffect, useState } from 'react';
import { apiFetch } from './api/apiFetch';
import { formatTid } from './etiketter';

export default function SenasteOverlamning() {
  const [overlamning, setOverlamning] = useState(null);
  const [error, setError] = useState('');

  useEffect(() => {
    async function hamta() {
      try {
        const response = await apiFetch('/api/handovers/latest');
        if (response.status === 204) return; // ingen överlämning än
        if (!response.ok) {
          setError('Kunde inte hämta överlämningen.');
          return;
        }
        setOverlamning(await response.json());
      } catch {
        setError('Kunde inte nå servern.');
      }
    }
    hamta();
  }, []);

  if (error) return <div className="errmsg" role="alert">{error}</div>;
  if (!overlamning) return null;

  return (
    <div className="handover">
      <div className="title">Överlämning från förra skiftet</div>
      <div className="msgtext">{overlamning.text}</div>
      <div className="meta" style={{ fontSize: 12, color: 'var(--muted)', marginTop: 4 }}>
        {overlamning.skapadAv} · {formatTid(overlamning.skapad)}
      </div>
    </div>
  );
}
