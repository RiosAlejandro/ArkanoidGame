#Arkanoid - Portafolio Project

##Overview

    Proyecto Arkanoid desarrollado en Unity como pieza de portafolio.
    Enfocado en game feel, arquitectura clara y diseño de audio interactivo utilizando AudioMixer y Snapshots.

##Gameplay Mechanics

    Movimiento de bola (rebotes físicos 2D).

    Plataforma controlada por input.

    Destrucción de bloques.

    Progresión por niveles.

    Estados de juego (Menú, gameplay, win).


##Technical Architecture

BallAudio

    AudioMixer (Music / SFX)
    Snapshots
    Control de volumen

BallCollision

    Detecta las colisiones y destruye los bloques

BallMovement

    Movimiento de la bola
    Rebotes
    Fuerza de movimiento

ControllerSplash

    Maneja la escena SplashScene

GameManager

    Control de estados
    Conteo de bloques
    Reinicio de nivel
    Salida del juego

PlayerMovement

    Movimiento de la plataforma
    Control de velocidad de movimiento

##Audio Design

El objetivo es reforzar el impacto de cada colisión y mejorar la lectura del juego sin saturar al jugador.

AudioMixer:

    Grupos:

        Music
        SFX

Snapshots:

    Background: balance base.
    Effect: énfasis en colisiones.

Implementación:

    AudioSorce en la bola
    Disparo por eventos de colisión 2D
    Variación de pitch para evitar repetición
    Snapshot activo en impactos


##Challenges & Solutions

    Problema: los SFX no se escuchaban porque el snapshot base tenía SFX a -80 dB
    Solución: redefinir snapshots para que el estado base siempre sea audible
    Resultado: audio reactivo consistente

    Problema: 
    Solución: 
    Resultado: 

## Learnings

    Aprendí a usar AudioMixer de forma correcta
    Mejoré mi criterio de diseño de audio interactivo
    Reforcé buenas prácticas en colisiones 2D
    Entendí la diferencia entre reproducir audio y modificar estados del mixer


##Controls

    Movimiento Plataforma: A-W-S-D
    Salida de bola: SPACE
