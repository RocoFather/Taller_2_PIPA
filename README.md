# 🧟 Infested City Run

Videojuego 3D de tipo **Infinite Runner Shooter** desarrollado en **Unity 2022.3**.
El jugador corre por una ciudad infestada de zombies, esquiva obstáculos, recoge monedas y dispara a los enemigos mientras la velocidad aumenta progresivamente.

---

## 🎮 Mecánicas

- **Movimiento automático** hacia adelante con velocidad creciente
- **3 carriles** — cambio con `A` / `D`
- **Salto** con `Espacio`
- **Disparo** con `F` (elimina zombies, rebota en autos)
- **Monedas** flotantes recolectables
- **Dificultad progresiva** — cada minuto la velocidad aumenta ×1.10

---

## 📁 Estructura del proyecto

```
Assets/
├── Animaciones/       Controladores y clips de animacion
├── Sonidos/           Efectos de sonido y musica
├── Modelos/
│   ├── Personajes/    Modelos 3D de armas y personajes
│   ├── EntornoUrbano/ Assets de ciudad (KayKit)
│   └── Animados/      FBX con animaciones de personajes
├── Prefabs/
│   ├── Enemigos/      Zombie y vehiculos
│   └── Coleccionables/ Moneda y proyectil
├── Scripts/
│   ├── Jugador/       Player, Bullet, CoinRotador
│   ├── Enemigos/      Zombie, Vehiculo
│   ├── Entorno/       PlataformManager, Generator, Transl
│   └── Sistema/       GameManager, Coin, Obstacle, ElementoDestruible, Following_Camera, DificultadProgresiva
├── Escenas/           SampleScene
└── Interfaz/          Elementos de UI
```

---

## 👥 Integrantes

| Nombre | RUT |
|--------|-----|
| [Tu nombre aquí] | [Tu RUT] |
| [Nombre compañero] | [RUT compañero] |

---

## 🛠 Requisitos

- Unity 2022.3.62f1 o superior
- TextMeshPro (incluido)
