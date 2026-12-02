# Sistema de Diseño – Usaditos Hernando ("Boutique Lúdica")

Documento de referencia visual, originado en el proyecto de Stitch **Usaditos Hernando Tienda Online** (ID: `15780360776589513001`) y mantenido en sintonía con la implementación actual.

---

## 1. Filosofía y Personalidad de Marca

- **Afectuoso y Cercano:** Calidez hogareña y nostalgia artesanal, combinadas con eficiencia e-commerce.
- **Lúdico y Fresco:** Toques vivos de amarillo sol y naranja mandarina sobre verdes esmeralda profundos y fondos de algodón crudo / marfil.
- **Curaduría y Confianza:** Estados transparentes de las prendas (*Como nueva*, *Muy bueno*, *Nuevo con etiqueta*), detalles claros y cuidado en cada pieza.
- **Tono y Voz (Rioplatense con Voseo):** Cercano, empático y directo (`Elegí`, `Llevate`, `Buscá`). Moneda con formato argentino (`$ 12.800,00`).

---

## 2. Paleta de Colores (Paleta "Selva")

| Nombre del Token | Valor Hex | Rol y Uso Semántico |
|---|---|---|
| **Fondo (Canvas Base)** | `#FFFAEE` | Fondo general de la aplicación (tono crema/marfil suave). |
| **Superficies (Surface)** | `#FFFFFF` | Tarjetas de producto, contenedores modales, barra de navegación, menús. |
| **Principal (Primary)** | `#0B7A5E` | Verde esmeralda para botones de acción principal (CTA), logotipo, insignias activas. |
| **Principal Hover** | `#095F4A` | Estado hover de acciones primarias. |
| **Principal Suave (Tint)** | `#D6F2E7` | Fondos de chips, contenedor del carrito, ícono de marca, selecciones suaves. |
| **Acento Naranja (Accent 1)** | `#FF8A3D` | Badge del carrito, promociones, descuentos, elementos de atención destacada. |
| **Acento Amarillo (Accent 2)** | `#FFD23F` | Destacados lúdicos, estrellas, novedades y beneficios. |
| **Texto Principal (Text Main)** | `#14342B` | Títulos, precios y texto de alto contraste (reemplaza al negro puro). |
| **Texto Secundario (Text Muted)** | `#4F6B62` | Metadatos, talles, categorías, placeholders y etiquetas secundarias. |
| **Bordes Estructurales** | `#E8E2CF` | Delicado trazo tipo avena/lino para tarjetas, inputs y separadores. |
| **Error** | `#C8453A` | Mensajes y estados de error, validaciones y cancelaciones. |

### Reglas de Contraste y Accesibilidad
- Todo botón con fondo `#0B7A5E` debe llevar texto blanco (`#FFFFFF`) (relación de contraste superior a 4.5:1).
- Insignias, botones o fondos con `#FF8A3D` o `#FFD23F` deben usar tipografía en `#14342B` (nunca texto blanco sobre amarillo o naranja claro).
- Elementos interactivos táctiles con dimensión mínima de 44 × 44 px.

---

## 3. Tipografías

Fuentes cargadas desde Google Fonts en `Components/App.razor`:
```html
<link rel="preconnect" href="https://fonts.googleapis.com" />
<link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
<link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&family=Outfit:wght@500;600;700&display=swap" rel="stylesheet" />
```

- **Outfit (`--font-display`):**
  - Títulos (`h1`–`h4`), marca y títulos de sección.
  - Geométrica y amigable: aporta el tono lúdico de la marca.
  - La clase `.font-serif` se conserva como alias histórico (de cuando se usaba Fraunces) y hoy aplica Outfit.
- **Inter (`--font-sans`):**
  - Texto de cuerpo, formularios, botones, menús, talles y metadata.
  - Los precios y montos usan Inter con `font-variant-numeric: tabular-nums` para que las cifras se alineen.

---

## 4. Elevación y Espaciado

- **Estructura en capas (Tonal Layering):** Las tarjetas `#FFFFFF` se elevan de forma natural sobre el fondo crema `#FFFAEE`.
- **Bordes sutiles:** Contenedores delimitados por borde de `1px solid #E8E2CF`.
- **Sombras cálidas:** Sombras teñidas con el neutro `#14342B` en baja opacidad:
  - Reposo / Tarjetas: `0 2px 8px -2px rgba(20, 52, 43, 0.05), 0 1px 2px rgba(20, 52, 43, 0.03)`
  - Hover / Dropdowns: `0 8px 24px -4px rgba(20, 52, 43, 0.08), 0 2px 6px -1px rgba(20, 52, 43, 0.04)`
  - Sticky / Modales: `0 16px 36px -6px rgba(20, 52, 43, 0.12)`
- **Radios de redondeo:**
  - Tarjetas y paneles: `16px` (`rounded-lg` / `border-radius: 1rem`)
  - Botones e inputs: `10px` (`border-radius: 0.625rem`)
  - Chips, badges y píldoras: `9999px` (`rounded-pill`)

---

## 5. Pantallas y Mapeo a Componentes

Todas las pantallas están implementadas en `Components/Pages/`.

| Pantalla | Componente Blazor |
|---|---|
| Catálogo (desktop y mobile, responsive) | `Catalogo.razor` |
| Detalle de producto | `DetalleProducto.razor` |
| Tu carrito | `Carrito.razor` |
| Confirmar pedido | `ConfirmarPedido.razor` |
| Pedido confirmado | `PedidoConfirmado.razor` |
| Mis pedidos | `MisPedidos.razor` |
| Detalle de pedido | `DetallePedido.razor` |
| Consignación (pública) | `Consignacion.razor` |
| Iniciar sesión | `Login.razor` |
| Crear cuenta | `Registro.razor` |
| Admin - Pedidos | `Admin/PedidosAdmin.razor` |
| Admin - Detalle de pedido | `Admin/DetallePedidoAdmin.razor` |
| Admin - Productos | `Admin/ProductosAdmin.razor` |
| Admin - Formulario de producto | `Admin/ProductoFormAdmin.razor` |
| Admin - Categorías | `Admin/CategoriasAdmin.razor` |
| Admin - Proveedoras | `Admin/ProveedorasAdmin.razor` |
| Admin - Liquidaciones | `Admin/LiquidacionesAdmin.razor` |
