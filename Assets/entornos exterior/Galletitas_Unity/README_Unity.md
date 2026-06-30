# 🍪 Galletitas Display — Guía de Importación en Unity

## Contenido del paquete
    Galletitas_Unity/
    ├── Galletitas_display.fbx   ← Modelo 3D (texturas incrustadas)
    └── Textures/
        ├── galletas.png
        ├── harina.png
        ├── mezcla.png
        └── pan.png

---

## IMPORTACIÓN

1. Arrastrar la carpeta Galletitas_Unity/ al panel PROJECT de Unity
2. Seleccionar Galletitas_display.fbx → Inspector:
   - Scale Factor: 1
   - Convert Units: ON
   - Materials → Location: Use External Materials
   - Click APPLY

---

## MATERIALES CON TEXTURA (se asignan solos)

Los siguientes materiales tienen textura y ya están configurados:
  - tex_gal  → galletas.png
  - tex_har  → harina.png
  - tex_mez  → mezcla.png
  - tex_pan  → pan.png

Si alguna textura no aparece:
  1. Seleccionar el material en Project
  2. Albedo / Base Map → asignar la textura correspondiente de la carpeta Textures

---

## MATERIALES OPACOS (sin textura, van bien automático)
  black, cream, orange, pkg_c, pkg_t, pkg_w, purple, sign

---

## SI LOS MATERIALES SON ROSA/MAGENTA
  Edit → Render Pipeline → Upgrade Project Materials to URP
  O cambiar shader de cada material a: Universal Render Pipeline/Lit

---
Exportado desde Blender 5.1
