# 🏪 SuperMarket 3D — Guía de Importación en Unity

## 📦 Contenido del paquete
    SuperMarket_Unity/
    ├── SuperMarket.fbx          ← Modelo 3D (texturas incrustadas)
    └── Textures/
        └── cartelsupermercado.png

---

## 🚀 IMPORTACIÓN — Paso a paso

### 1. Agregar el modelo a Unity
Arrastrá la carpeta SuperMarket_Unity/ completa al panel PROJECT de Unity.

### 2. Configurar el FBX (Inspector)
Seleccioná SuperMarket.fbx en el Project → Inspector:
  Model Tab:
    - Scale Factor: 1
    - Convert Units: ON
    - Generate Lightmap UVs: ON
  Materials Tab:
    - Material Creation Mode: Import via MaterialDescription
    - Location: Use External Materials
Hacer click en APPLY.

---

## 🪟 PROBLEMA 1: Vidrios invisibles → SOLUCIÓN

Los materiales de vidrio se deben configurar manualmente.

=== URP (Universal Render Pipeline) ===
1. Project → buscar material "M_Glass"
2. Inspector:
   - Surface Type → Transparent
   - Base Map → Color celeste (R:178 G:224 B:242), Alpha: 50
   - Smoothness → 0.95
3. Repetir para: Door_Glass_Left, Door_Glass_Right,
                 Window_Glass_Left, Window_Glass_Right

=== Built-in Pipeline (Standard Shader) ===
1. Seleccionar material M_Glass
2. Rendering Mode → Transparent
3. Albedo → Color celeste, Alpha = 50
4. Smoothness → 0.95

---

## 🖼️ PROBLEMA 2: Textura del cartel no aparece → SOLUCIÓN

1. Seleccioná el material "M_SignTexture" en el Project
2. Clic en el slot de Albedo / Base Map (círculo vacío)
3. Seleccioná "cartelsupermercado" de la carpeta Textures
4. ¡Listo! El letrero aparece con el logo.

---

## 💡 LUCES INTERIORES

Si el interior se ve muy oscuro:
1. Seleccioná Light_Int_1, Light_Int_2, Light_Int_3, Light_Int_4 en la Hierarchy
2. Intensity → 3 a 5 (URP) o 2 a 3 (Built-in)
3. Color: RGB (255, 224, 166) — tono cálido amarillo

---

## ⚠️ SI LOS MATERIALES SON ROSA/MAGENTA

Menú Unity: Edit → Render Pipeline → Upgrade Project Materials to URP
O seleccioná todos los materiales rosas y cambiá el Shader a:
  URP:      Universal Render Pipeline/Lit
  Built-in: Standard

---
Creado con Blender 5.1 | Estilo Toy Diorama Stylized
