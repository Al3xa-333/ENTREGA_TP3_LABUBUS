# 🧊 Heladera — Guía de Importación en Unity

## Contenido del paquete
    Heladera_Unity/
    ├── Heladera.fbx         ← Modelo 3D (4 heladeras, texturas incrustadas)
    └── Textures/            ← 14 texturas de productos
        ├── Botella Agua.png
        ├── Botella Jugo de naranja.png
        ├── Botella Kefir.png
        ├── Botella Leche.png
        ├── Botella Yogurt.png
        ├── Carton chocolatada.png
        ├── Carton con leche.png
        ├── Crema de leche.png
        ├── Leche de almendras.png
        ├── Manteca.png
        ├── Pote Yogurt frutilla.png
        ├── Pote Yogurt.png
        ├── Queso crema.png
        └── Queso Mozarella.png

---

## IMPORTACIÓN

1. Arrastrar la carpeta Heladera_Unity/ al panel PROJECT de Unity
2. Seleccionar Heladera.fbx → Inspector:
   - Scale Factor: 1
   - Convert Units: ON
   - Materials → Location: Use External Materials
   - Click APPLY

El modelo incluye 4 heladeras (Heladera, Heladera.001, .002, .003).

---

## VIDRIO DE LA PUERTA (problema más común)

El material "glass" necesita configuración manual:

URP:
  1. Seleccionar material "glass" en Project
  2. Surface Type → Transparent
  3. Base Map → color gris claro, Alpha: 40
  4. Smoothness → 0.95

Built-in:
  1. Seleccionar material "glass"
  2. Rendering Mode → Transparent
  3. Albedo → gris claro, Alpha: 40
  4. Smoothness → 0.95

---

## MATERIALES CON TEXTURA (14 etiquetas de productos)
Cada material T_xxx ya tiene su textura vinculada:
  T_agua      → Botella Agua.png
  T_jugo      → Botella Jugo de naranja.png
  T_kefir     → Botella Kefir.png
  T_leche     → Botella Leche.png
  T_yogurt_b  → Botella Yogurt.png
  T_crt_choc  → Carton chocolatada.png
  T_crt_lche  → Carton con leche.png
  T_crema_l   → Crema de leche.png
  T_almendras → Leche de almendras.png
  T_manteca   → Manteca.png
  T_yfrutilla → Pote Yogurt frutilla.png
  T_ypote     → Pote Yogurt.png
  T_qcrema    → Queso crema.png
  T_qmoza     → Queso Mozarella.png

Si alguna no aparece: seleccionar el material → Albedo/Base Map → asignar PNG

---

## SI LOS MATERIALES SON ROSA/MAGENTA
  Edit → Render Pipeline → Upgrade Project Materials to URP

---
Exportado desde Blender 5.1
