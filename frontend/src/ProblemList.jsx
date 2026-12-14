import { useEffect, useState } from 'react';
import { apiFetch } from './api/apiFetch';
import { KATEGORI, SVARIGHETSGRAD, formatTid } from './etiketter';

export default function ProblemList({ visaVar, onSelect }) {
  const [problem, setProblem] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    async function hamta() {
      try {
        const response = await apiFetch('/api/problems?status=open');
        if (!response.ok) {
          setError('Kunde inte hämta problemen. Försök igen.');
          return;
        }
        setProblem(await response.json());
      } catch {
        setError('Kunde inte nå servern. Försök igen.');
      } finally {
        setLoading(false);
      }
    }
    hamta();
  }, []);

  if (loading) return <p className="empty">Laddar…</p>;
  if (error) return <div className="errmsg" role="alert">{error}</div>;
  if (problem.length === 0) return <div className="empty">Inga öppna problem</div>;

  // Listan kommer redan sorterad från API:t: Hög först, äldst först (US-3.1).
  return problem.map((p) => (
    <div
      key={p.id}
      className="card clickable"
      role="button"
      tabIndex={0}
      onClick={() => onSelect(p.id)}
    >
      <div className="head">
        <div className="title">{p.plats}</div>
        <span className={`badge b-${p.svarighetsgrad}`}>{SVARIGHETSGRAD[p.svarighetsgrad]}</span>
      </div>
      <div className="meta" style={{ marginTop: 0 }}>
        {visaVar && `${p.var} · `}{KATEGORI[p.kategori]}
      </div>
      <div>{p.beskrivning}</div>
      <div className="meta">Loggat {formatTid(p.skapad)}</div>
    </div>
  ));
}
