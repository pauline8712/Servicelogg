import { useState } from 'react';
import { apiFetch } from './api/apiFetch';
import { KATEGORI, SVARIGHETSGRAD } from './etiketter';

const TOMT = { kategori: '', plats: '', svarighetsgrad: '', beskrivning: '' };

export default function NyttProblem({ ombord, befintlig, onSparat, onAvbryt, onLogout }) {
  // Vid ändring (US-3.8) fylls formuläret i med problemets nuvarande uppgifter.
  const [form, setForm] = useState(
    befintlig
      ? { kategori: befintlig.kategori, plats: befintlig.plats, svarighetsgrad: befintlig.svarighetsgrad, beskrivning: befintlig.beskrivning }
      : TOMT,
  );
  const [fel, setFel] = useState({});
  const [sparar, setSparar] = useState(false);
  const [error, setError] = useState('');

  function andra(falt, varde) {
    setForm({ ...form, [falt]: varde });
  }

  async function spara() {
    // Samma kontroll som API:t: tomma fält markeras direkt.
    const tomma = {};
    for (const falt of Object.keys(TOMT)) if (!form[falt].trim()) tomma[falt] = true;
    setFel(tomma);
    setError('');
    if (Object.keys(tomma).length) return;

    setSparar(true);
    try {
      const response = await apiFetch(befintlig ? `/api/problems/${befintlig.id}` : '/api/problems', {
        method: befintlig ? 'PUT' : 'POST',
        body: JSON.stringify(form),
      });
      if (response.ok) {
        onSparat();
        return;
      }
      // Formuläret töms inte vid fel, så det som skrevs finns kvar (US-2.1).
      const body = await response.json().catch(() => null);
      if (body?.errors) {
        setFel(Object.fromEntries(Object.keys(body.errors).map((f) => [f, true])));
        setError(Object.values(body.errors).flat().join(' '));
      } else {
        setError(body?.detail ?? 'Kunde inte spara problemet. Försök igen.');
      }
    } catch {
      setError('Kunde inte nå servern. Det du skrev finns kvar. Försök igen.');
    } finally {
      setSparar(false);
    }
  }

  const klass = (falt) => (fel[falt] ? 'field err' : 'field');

  return (
    <>
      <header className="bar">
        <div className="top">
          <button className="link" onClick={onAvbryt}>‹ Tillbaka</button>
          <button className="link" onClick={onLogout}>Logga ut</button>
        </div>
        <h2 style={{ marginTop: 8 }}>{befintlig ? 'Ändra problem' : 'Nytt problem'}</h2>
      </header>
      <main>
        {!befintlig && (
          <div className="note">
            {ombord
              ? 'Problemet kopplas till den aktuella avgången för ditt fartyg.'
              : 'Problemet kopplas till terminalen, inte till någon avgång.'}
          </div>
        )}
        <div className={klass('kategori')}>
          <label htmlFor="kategori">Kategori</label>
          <select id="kategori" value={form.kategori} onChange={(e) => andra('kategori', e.target.value)}>
            <option value="">Välj kategori…</option>
            {Object.entries(KATEGORI).map(([varde, text]) => (
              <option key={varde} value={varde}>{text}</option>
            ))}
          </select>
          <div className="note" style={{ marginTop: 6 }}>
            ⚠ Säkerhetsärenden loggas inte här. Använd säkerhetsrapporteringen. Är du osäker, fråga skiftledaren.
          </div>
        </div>
        <div className={klass('plats')}>
          <label htmlFor="plats">Plats</label>
          <input id="plats" maxLength={100} value={form.plats} onChange={(e) => andra('plats', e.target.value)}
            placeholder={ombord ? 'T.ex. Däck 7, hytt 7312 eller Restaurang' : 'T.ex. Incheckning eller Väntehall'} />
        </div>
        <div className={klass('svarighetsgrad')}>
          <label>Svårighetsgrad</label>
          <div className="sevs">
            {['Lag', 'Medel', 'Hog'].map((varde) => (
              <label key={varde}>
                <input type="radio" name="svarighetsgrad" value={varde}
                  checked={form.svarighetsgrad === varde} onChange={() => andra('svarighetsgrad', varde)} />
                <span>{SVARIGHETSGRAD[varde]}</span>
              </label>
            ))}
          </div>
        </div>
        <div className={klass('beskrivning')}>
          <label htmlFor="beskrivning">Beskrivning</label>
          <textarea id="beskrivning" maxLength={1000} value={form.beskrivning}
            onChange={(e) => andra('beskrivning', e.target.value)}
            placeholder="Vad är problemet? Skriv gärna om en passagerare har påpekat det." />
        </div>
        {Object.keys(fel).length > 0 && !error && (
          <div className="errmsg" role="alert">Fyll i kategori, plats, svårighetsgrad och beskrivning.</div>
        )}
        {error && <div className="errmsg" role="alert">{error}</div>}
        <button className="primary" onClick={spara} disabled={sparar}>{sparar ? 'Sparar…' : 'Spara'}</button>
        <button onClick={onAvbryt} disabled={sparar}>Avbryt</button>
      </main>
    </>
  );
}
