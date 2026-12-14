// API:t skickar värden utan å, ä och ö (t.ex. "Hog"). Här finns texten som visas.
export const KATEGORI = {
  Hytt: 'Hytt',
  RestaurangButik: 'Restaurang/butik',
  Stad: 'Städ',
  SkyltningHitta: 'Skyltning/hitta',
  TeknikWifi: 'Teknik/wifi',
  Ovrigt: 'Övrigt',
};

export const SVARIGHETSGRAD = { Hog: 'Hög', Medel: 'Medel', Lag: 'Låg' };

export const ROLL = {
  Besattning: 'Besättning',
  Hamnpersonal: 'Hamnpersonal',
  Skiftledare: 'Skiftledare',
  Ruttansvarig: 'Ruttansvarig',
};

export const STATUS = {
  Oppen: 'Öppen',
  Atgardad: 'Åtgärdad',
  KanInteAtgardasOmbord: 'Kan inte åtgärdas ombord',
};

export function formatTid(iso) {
  return new Date(iso).toLocaleString('sv-SE', { dateStyle: 'short', timeStyle: 'short' });
}
