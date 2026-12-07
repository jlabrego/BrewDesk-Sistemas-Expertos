// src/components/ClienteCard.ts

// --- ZONA 1: EL CONTRATO (INTERFAZ) ---
// Espejo del DTO ClienteResponseDto del backend en C#
export interface ClienteCardProps {
    idCliente: number;
    nombre: string;
    telefono: string;
    direccion: string;
}

// --- ZONA 2: LA FIRMA (FUNCIÓN PRESENTACIONAL) ---
export function ClienteCard({ idCliente, nombre, telefono, direccion }: ClienteCardProps): string {
    // --- ZONA 3: EL CEREBRO (LÓGICA) ---
    // Vacío por ahora: componente puramente presentacional

    // --- ZONA 4: EL RENDERIZADO (HTML) ---
    return `
        <article class="cliente-card" style="border: 1px solid #444; padding: 1rem; margin: 1rem 0; border-radius: 8px;">
            <small style="color: #888;">ID Cliente: ${idCliente}</small>
            <h3>${nombre}</h3>
            <p><strong>Teléfono:</strong> ${telefono}</p>
            <p><strong>Dirección:</strong> ${direccion}</p>
            <button disabled style="cursor: not-allowed; opacity: 0.6;">
                Ver Pedidos (Próximamente)
            </button>
        </article>
    `;
}