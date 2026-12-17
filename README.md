# Grupo 2 - Reproductor Musical con efectos visuales

Proyecto de Computación Gráfica. Universidad de las Fuerzas Armadas ESPE.

Integrantes: Daniela Freire, Valeria Guaiguacundo e Ismael Trávez.

## Descripción

Aplicación de escritorio en C# (Windows Forms, .NET Framework 4.7.2) que reproduce archivos MP3 o WAV y convierte la señal de audio en efectos visuales en tiempo real. Los algoritmos gráficos están escritos con código propio sobre un lienzo de píxeles. NAudio se usa solo para reproducir el audio y calcular la FFT.

## Funciones

- Reproductor: abrir MP3 o WAV, reproducir, pausar, detener y volumen.
- Análisis de audio: amplitud (RMS), FFT y 32 bandas de frecuencia.
- Efectos: forma de onda, espectro de barras, figuras geométricas, curvas Bézier y B-Spline, cubo 3D wireframe.
- Recorte: ventana de recorte con margen ajustable.
- Personalización: elección de efecto y de paleta de colores.

## Algoritmos implementados

| Algoritmo | Archivo |
|---|---|
| DDA y Bresenham | Algoritmos/Lineas.cs |
| Punto medio para círculos y elipses | Algoritmos/Circulos.cs |
| Flood Fill | Algoritmos/Relleno.cs |
| Cohen-Sutherland y Sutherland-Hodgman | Algoritmos/Recorte.cs |
| Transformaciones 2D | Algoritmos/Transformaciones2D.cs |
| Bézier y B-Spline | Algoritmos/Curvas.cs |
| Transformaciones 3D y perspectiva | Algoritmos/Transformaciones3D.cs |
| FFT (NAudio) | Audio/AnalizadorAudio.cs |

## Reparto del trabajo

- Valeria Guaiguacundo: estructura, lienzo, líneas, reproductor, análisis de audio, forma de onda y espectro.
- Daniela Freire: círculos y elipses, relleno, recorte, transformaciones 2D y efecto de figuras.
- Ismael Trávez: curvas, transformaciones 3D, perspectiva, efectos de curvas y cubo 3D, paletas de colores.

## Cómo ejecutar

1. Abrir `Grupo2ReproductorMusical.sln` en Visual Studio.
2. Compilar con Ctrl+Shift+B. Visual Studio descarga NAudio 1.10.0 desde NuGet la primera vez.
3. Ejecutar con F5, pulsar "Abrir archivo" y elegir una canción.
