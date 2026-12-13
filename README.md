# Grupo 2 - Reproductor Musical con efectos visuales

Proyecto de Computación Gráfica. Universidad de las Fuerzas Armadas ESPE.

Integrantes: Daniela Freire, Valeria Guaiguacundo e Ismael Trávez.

## Descripción

Aplicación de escritorio en C# (Windows Forms, .NET Framework 4.7.2) que reproduce archivos MP3 o WAV y convierte la señal de audio en efectos visuales en tiempo real. Los algoritmos gráficos están escritos con código propio sobre un lienzo de píxeles. NAudio se usa solo para reproducir el audio y calcular la FFT.

## Cómo ejecutar

1. Abrir `Grupo2ReproductorMusical.sln` en Visual Studio.
2. Compilar con Ctrl+Shift+B. Visual Studio descarga NAudio 1.10.0 desde NuGet la primera vez.
3. Ejecutar con F5, pulsar "Abrir archivo" y elegir una canción.
