// Token sparas bara i minnet (vecka 4), inte i localStorage.
// Det gör att en skadlig kod på sidan inte kan läsa den från lagringen,
// och att man loggas ut när sidan laddas om.
let accessToken = null;

export function setToken(token) {
  accessToken = token;
}

export function getToken() {
  return accessToken;
}

export function clearToken() {
  accessToken = null;
}
