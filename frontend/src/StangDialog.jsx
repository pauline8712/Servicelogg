import { useState } from 'react';
import { apiFetch } from './api/apiFetch';

const VAL = [
  { varde: 'Atgardad', text: 'Åtgärdad' },
  { varde: 'KanInteAtgardasOmbord', text: 'Kan inte åtgärdas ombord' },
];

export default function StangDialog({ id, onStangt, onAvbryt }) {
  const [status, setStatus] = useState('');
  const [vad, setVad] = useState('');
  const [sparar, setSparar] = useState(false);
  const [error, setError] = useState('');

  async function stang() {
    // Samma kontroll som API:t, så att användaren får svar direkt
    if (!status) return setError('Välj Åtgärdad eller Kan inte åtgärdas ombord');
    if (!vad.trim()) return setError('Skriv kort vad som gjordes');

    setSparar(true);
    setError('');
    try {
      const response = await apiFetch(`/api/problems/${id}/close`, {
        method: 'POST',
        body: JSON.stringify({ status, vadSomGjordes: vad }),
      });
      if (response.ok) {
        onStangt(VAL.find((v) => v.varde === status).text);
        return;
      }
      // 400 och 409 skickar meddelandet i "detail" (ProblemDetails)
      const fel = await response.json().catch(() => null);
      setError(fel?.detail ?? 'Kunde inte stänga problemet. Försök igen.');
    } catch {
      setError('Kunde inte nå servern. Försök igen.');
    } finally {
      setSparar(false);
    }
  }

  return (
    <div className="modal-bg">
      <div className="modal" role="dialog" aria-label="Stäng problemet">
        <h3>Stäng problemet</h3>
        <div>
          <label>Status</label>
          <div className="sevs">
            {VAL.map((v) => (
              <label key={v.varde}>
                <input type="radio" name="status" value={v.varde}
                  checked={status === v.varde} onChange={() => setStatus(v.varde)} />
                <span>{v.text}</span>
              </label>
            ))}
          </div>
        </div>
        <div>
          <label htmlFor="vad">Vad gjordes?</label>
          <textarea id="vad" placeholder="T.ex. Tekniker bytte blandaren"
            value={vad} onChange={(e) => setVad(e.target.value)} />
        </div>
        {error && <div className="errmsg" role="alert">{error}</div>}
        <button className="primary" onClick={stang} disabled={sparar}>
          {sparar ? 'Stänger…' : 'Stäng'}
        </button>
        <button onClick={onAvbryt} disabled={sparar}>Avbryt</button>
      </div>
    </div>
  );
}
