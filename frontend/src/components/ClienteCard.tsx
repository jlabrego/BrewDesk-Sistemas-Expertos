export interface ClienteCardProps {
  idCliente: number
  nombre: string
  telefono: string
  direccion: string | null
}

function escapeHtml(value: string): string {
  return value
    .replaceAll('&', '&amp;')
    .replaceAll('<', '&lt;')
    .replaceAll('>', '&gt;')
    .replaceAll('"', '&quot;')
    .replaceAll("'", '&#039;')
}

export function ClienteCard({ idCliente, nombre, telefono, direccion }: ClienteCardProps): string {
  const direccionTexto = direccion?.trim() ? escapeHtml(direccion.trim()) : 'No registrada'

  return `
    <article class="cliente-card">
      <div class="cliente-card__top">
        <span class="cliente-card__id">ID Cliente #${idCliente}</span>
        <span class="cliente-card__tag">Directorio BrewDesk</span>
      </div>
      <h2>${escapeHtml(nombre)}</h2>
      <p><span>Teléfono</span>${escapeHtml(telefono)}</p>
      <p><span>Dirección</span>${direccionTexto}</p>
      <button type="button" disabled>Ver detalle · Próximamente</button>
    </article>
  `
}
