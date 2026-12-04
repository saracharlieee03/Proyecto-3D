# ¡Que no te atrape!

Juego de plataformas en 3D hecho en Unity 6 para la clase de desarrollo de videojuegos. Recoge todas las monedas de cada nivel antes de que se acabe el tiempo, esquiva las trampas y escapa de los enemigos que te persiguen.

## ▶ Jugar en el navegador

**[Jugar ahora](https://TU-USUARIO.github.io/NOMBRE-DEL-REPOSITORIO/)**

No hay que instalar nada. Funciona mejor en Chrome o Edge desde un computador.

## Controles

| Tecla | Acción |
|---|---|
| WASD o flechas | Moverse |
| Shift | Correr (gasta energía) |
| Espacio | Saltar |
| Esc | Pausa |
| M | Activar / silenciar música |
| R | Reintentar (en Game Over) |

## Cómo se juega

- Hay **3 niveles**. En cada uno aparecen más enemigos y van más rápido.
- Los enemigos rojos **no saben saltar**: súbete a los cubos para escapar.
- **Nivel 2:** aparecen aspas giratorias (sáltalas).
- **Nivel 3:** aparecen pinchos (pasa cuando se esconden).
- Usa el **ascensor** para llegar a la torre, donde suele haber premios.
- Puedes elegir la dificultad en el menú: Fácil, Normal o Difícil.

### Power-ups

- 🪙 **Moneda:** +10 puntos
- ❤️ **Corazón:** +1 vida
- ⚡ **Rayo:** súper velocidad por unos segundos
- 🧊 **Cristal de hielo:** congela a los enemigos 5 segundos

## Lo que se trabajó en el proyecto

1. Movimiento del personaje con el Input System y cámara que lo sigue
2. Salto
3. Enemigo con **máquina de estados** (Patrullar → Perseguir → Atacar) y vida del jugador
4. Música y efectos de sonido
5. Menú principal, pausa, Game Over y Victoria
6. Mejoras: niveles, monedas, power-ups, trampas, plataformas móviles, HUD y récord

## Abrir el proyecto en Unity

1. Instala **Unity Hub** y **Unity 6.6 (6000.6.11f1)**.
2. Descarga este repositorio: botón verde **Code → Download ZIP**.
3. Descomprímelo y en Unity Hub haz clic en **Add → Add project from disk**.
4. Abre la escena del menú en `Assets/Scenes` y presiona **Play**.

## Créditos

- Desarrollado por: Sara Vanessa Barrera Taborda
- Clase de desarrollo de videojuegos en Unity
