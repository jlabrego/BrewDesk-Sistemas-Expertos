// src/main.ts
import './style.css'
import { ClienteCard } from './components/ClienteCard'

const app = document.querySelector<HTMLDivElement>('#app')

if (app) {
  const clientesMock = [
    {
      idCliente: 1,
      nombre: 'Cafetería El Roble',
      telefono: '9988-7766',
      direccion: 'Tegucigalpa, Honduras'
    },
    {
      idCliente: 2,
      nombre: 'Tostaduría La Montaña',
      telefono: '9876-5432',
      direccion: 'San Pedro Sula, Cortés'
    },
    {
      idCliente: 3,
      nombre: 'Bistro Aroma y Grano',
      telefono: '9512-3489',
      direccion: 'El Progreso, Yoro'
    }
  ]

  app.innerHTML = `
    <main>
      <h1>Directorio de Clientes - BrewDesk</h1>
      <p>Explora los clientes registrados en el catálogo (datos de prueba).</p>

      <section class="clientes-container">
        ${clientesMock.map((cliente) => ClienteCard(cliente)).join('')}
      </section>
    </main>
  `
}