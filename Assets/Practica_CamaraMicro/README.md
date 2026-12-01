# Práctica: Cámara y micrófono

Interfaces Multimodales (Parte 1). Unity 6000.6.5f1, URP e Input System.

Cada ejercicio está en una escena de [`Scenes/`](Scenes) y sus scripts en [`Scripts/`](Scripts). Abre la escena y pulsa **Play**.

| Ejercicio | Escena | Scripts |
|---|---|---|
| 1. Sonidos con guerreros | [`Ej1_Guerreros`](Scenes/Ej1_Guerreros.unity) | `CuboEmisor`, `MovimientoCubo`, `HumanoideReceptor`, `EscudoReceptor`, `CuernoDeGuerra` |
| 2. Micrófono | [`Ej2_Microfono`](Scenes/Ej2_Microfono.unity) | `Recorder`, `PrimeraPersona` |
| 3, 4 y 5. Cámara | [`Ej3_Camara`](Scenes/Ej3_Camara.unity) | `TV`, `Recorder`, `PrimeraPersona` |

## Ejercicio 1: sonidos con guerreros

![Escena del ejercicio 1](Media~/ej1.png)
**Controles:** WASD o flechas para mover el cubo. Al tocar un Lich avanzan los Footman, y al tocar un Footman avanzan los Lich.

**Cómo se hizo:** 3 Footman y 3 Lich, cada uno con `AudioSource`, `Animator` (reposo y carrera), collider y `Rigidbody` cinemático. El cubo lanza un evento al chocar y el otro grupo camina hasta su escudo. Suena un cuerno al empezar a moverse un grupo y un golpe de espada cuando cada guerrero llega.

| Script | Función |
|---|---|
| [`CuboEmisor.cs`](Scripts/CuboEmisor.cs) | Lanza un evento según el tipo de guerrero que toca el cubo. |
| [`MovimientoCubo.cs`](Scripts/MovimientoCubo.cs) | Mueve el cubo con el teclado. |
| [`HumanoideReceptor.cs`](Scripts/HumanoideReceptor.cs) | Recibe el evento, camina hasta el escudo, anima al guerrero y reproduce el sonido de llegada. |
| [`EscudoReceptor.cs`](Scripts/EscudoReceptor.cs) | Reparte los puntos de llegada delante del escudo. |
| [`CuernoDeGuerra.cs`](Scripts/CuernoDeGuerra.cs) | Toca el cuerno la primera vez que se mueve cada grupo. |

## Ejercicio 2: micrófono

![Escena del ejercicio 2](Media~/ej2.png)
**Controles:** **R** reproduce por los altavoces lo que capta el micrófono y **T** lo para. WASD o flechas para caminar, clic para mirar con el ratón y Esc para liberarlo. Conviene usar auriculares para evitar acoplamientos.

**Cómo se hizo:** espacio abierto con una pantalla central y dos altavoces con `AudioSource` 3D. `Microphone.Start` graba en un clip circular de 10 s que los altavoces reproducen con un margen de 0,1 s. `Microphone.End` detiene la captura.

El micrófono se elige en el Inspector (objeto `Altavoces`, campo **Microfono**) escribiendo parte de su nombre. Está puesto en `Webcam`; **en otro equipo, déjalo vacío** para usar el primero disponible.

| Script | Función |
|---|---|
| [`Recorder.cs`](Scripts/Recorder.cs) | Lista los micrófonos, elige uno e inicia y detiene la reproducción. |
| [`PrimeraPersona.cs`](Scripts/PrimeraPersona.cs) | Movimiento y vista en primera persona. |

## Ejercicios 3, 4 y 5: cámara

![Escena del ejercicio 3](Media~/ej3.png)
**Controles:** **S** inicia o reanuda, **O** pausa, **P** detiene y **X** captura un fotograma. R y T siguen manejando el micrófono. Aquí se camina solo con las flechas, porque S se usa para la cámara.

**Cómo se hizo:**

- **Ej. 3:** es la escena anterior; un `WebCamTexture` se asigna a `mainTexture` del material de la pantalla y se controla con `Play`, `Pause` y `Stop`.
- **Ej. 4:** la consola muestra las cámaras detectadas y la que está en uso.
- **Ej. 5:** cada fotograma se copia a un `Texture2D`, se conserva en memoria y se guarda como PNG numerado en `Application.persistentDataPath/Capturas`. La consola indica la ruta.

La cámara se puede elegir en `Escenario/Pantalla`, campo **Camara** (vacío: la primera).

| Script | Función |
|---|---|
| [`TV.cs`](Scripts/TV.cs) | Selecciona la cámara, la muestra en la pantalla y guarda las capturas. |
| [`Recorder.cs`](Scripts/Recorder.cs) | Micrófono y altavoces, como en el ejercicio 2. |
| [`PrimeraPersona.cs`](Scripts/PrimeraPersona.cs) | Movimiento y vista en primera persona. |

## Recursos

- Asset Store: *Mini Legion Footman PBR HP Polyart*, *Mini Legion Lich PBR HP Polyart* y *Low Poly Nature Pack Lite*.
- Sonidos de [`Audio/`](Audio): cuerno vikingo y espada (`katana` queda sin usar).
