import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './index.css'
import App from './App.jsx'
import PublikSida from './PublikSida.jsx'

// ?avgang=12 i adressen visar avgångens publika sida utan inloggning (V-7).
const avgang = new URLSearchParams(window.location.search).get('avgang')

createRoot(document.getElementById('root')).render(
  <StrictMode>
    {avgang ? <PublikSida id={avgang} /> : <App />}
  </StrictMode>,
)
