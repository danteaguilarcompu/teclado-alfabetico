# Teclado Alfabético en C#

[![Open in GitHub Codespaces](https://github.com/codespaces/badge.svg)](https://codespaces.new/danteaguilarcompu/teclado-alfabetico)

### ▶ [Abrir directamente en GitHub Codespaces](https://codespaces.new/danteaguilarcompu/teclado-alfabetico)

`https://codespaces.new/danteaguilarcompu/teclado-alfabetico`

> **Versión web (recomendada para abrir directamente):** la carpeta
> `TecladoAlfabeticoWeb/` (Blazor en C#) **arranca sola** al crear el
> Codespace y **se abre en una pestaña dentro de Codespaces** (puerto 8080):
> no hace falta terminal ni instalar extensiones. La primera vez espera
> 1–2 minutos; si la pestaña no se abre sola, pestaña **Puertos → 8080 →
> globo terráqueo** (se abre en tu navegador).
> La versión de **consola** (`TecladoAlfabetico/`) se mantiene tal cual: ver
> el apartado 1 de abajo (`cd TecladoAlfabetico` y `dotnet run`).

---

Proyecto de la tarea **«Entrega Tarea Teclado Alfabético»**: un teclado alfanumérico
con mayúsculas/minúsculas, barra espaciadora, borrado y área de escritura, que además
muestra en todo momento **la conversión de cada tecla a binario**, explicando qué
recibe la CPU.

Incluye mejoras tecnológicas: **codificación UTF-8 real** (los bytes que viajan de
verdad), **bus de datos animado** y **telemetría de la sesión**.

Se ha hecho como **aplicación de consola** para que funcione directamente en
**GitHub Codespaces** (que no puede mostrar ventanas de Windows Forms).

---

## 1. Cómo ejecutar en GitHub Codespaces

El proyecto está preparado para funcionar directamente en **GitHub Codespaces**
(incluye `.devcontainer/devcontainer.json` con .NET listo para usar).

1. Sube el proyecto a un repositorio de GitHub (puede ser privado).
2. En el repositorio: **Code → Codespaces → Create codespace on main**.
3. Espera a que se cree el entorno y abre un terminal (`` Ctrl+` ``).
4. Ejecuta:

```bash
cd TecladoAlfabetico
dotnet run
```

Requiere **.NET SDK 8** o superior (Codespaces lo instala automáticamente).
Si tu SDK es de otra versión, cambia `net8.0` en `TecladoAlfabetico.csproj`
por la que tengas instalada (`dotnet --list-sdks`); el proyecto ya lleva
`RollForward` para ejecutarse también con versiones más nuevas.

> La aplicación es de consola a propósito: las ventanas de Windows Forms no
> se pueden mostrar en Codespaces (Linux).

## 2. Controles

| Tecla | Acción |
|---|---|
| Letras, números y símbolos | Escriben en el área de escritura |
| **Tab** | Botón **Mayús**: activa/desactiva las mayúsculas |
| **Shift** | Mayúscula puntual (la gestiona el sistema) |
| **Espacio** | Barra espaciadora |
| **Retroceso / Supr** | Borrado |
| **← → Inicio Fin** | Mover el cursor |
| **Enter** | Nueva línea |
| **F3** | Activa/desactiva la animación del bus de datos |
| **Esc** | Salir |

## 3. Estructura del proyecto

```
TecladoAlfabetico/
├── TecladoAlfabetico.csproj   → configuración del proyecto
├── Program.cs                → bucle principal y traducción de las teclas físicas
├── Teclado.cs                → estado: texto, cursor, mayúsculas y conversiones
├── CodigoBinario.cs          → conversión carácter → código → binario
└── Pantalla.cs               → dibujo de la interfaz en la consola
```

## 4. Cómo llega una tecla a la CPU en binario

1. Pulsas una tecla. El hardware del teclado envía un **scancode** al ordenador.
2. El sistema operativo lo traduce a un **código de carácter** (ASCII/Unicode): `'A' = 65`.
3. Ese código se representa con **8 bits (1 byte)**: `65 = 01000001`.
4. La **CPU** recibe ese byte y lo interpreta como el carácter `'A'` según la tabla de codificación.

Cada bit vale una potencia de 2 (128, 64, 32, 16, 8, 4, 2, 1). Por ejemplo,
`'A' = 65 = 64 + 1 = 01000001`.

| Tecla | Código | Binario |
|---|---|---|
| `A` | 65 | `0100 0001` |
| `a` | 97 | `0110 0001` |
| `Ñ` | 209 | `1101 0001` |
| `ñ` | 241 | `1111 0001` |
| espacio | 32 | `0010 0000` |
| retroceso | 8 | `0000 1000` |
| enter | 10 | `0000 1010` |
| suprimir | 127 | `0111 1111` |

> **Dato curioso:** mayúscula y minúscula solo cambian **el bit 32**:
> `'A'=0100 0001` y `'a'=0110 0001`.

> **UTF-8:** el binario del panel es el *código* del carácter, pero el texto viaja
> al ordenador en **UTF-8**: `'A'` ocupa 1 byte, `'ñ'` ocupa 2 bytes
> (`11000011 10110001`) y `'€'` ocupa 3 bytes. El programa muestra ambos para ver
> la diferencia entre *código* y *codificación*.

> **Bus de datos:** al pulsar una tecla, el byte viaja animado por el bus hasta la
> CPU (se activa/desactiva con F3).

El programa muestra esto en vivo: tecla pulsada, su código, el byte en binario,
el peso de cada bit, los bytes UTF-8 y la frase que resume lo que interpreta la CPU.
Además lleva una pequeña **telemetría**: teclas pulsadas, bytes enviados a la CPU
y carácter más usado.

## 5. Ejemplo de ejecución

```
              TECLADO ALFABÉTICO  ·  C# en consola

  Área de escritura:
  ┌──────────────────────────────────────────────────────────────┐
  │ Hola MUNDO! ñ█                                               │
  │                                                              │
  │                                                              │
  └──────────────────────────────────────────────────────────────┘

  Teclado en pantalla:    MAYÚS: OFF   (Tab para activar)
  ┌──────────────────────────────────────────────────────────────┐
  │      Q   W   E   R   T   Y   U   I   O   P                   │
  │       A   S   D   F   G   H   J   K   L  [Ñ]                 │
  │     Z   X   C   V   B   N   M   ⌫           ESPACIO          │
  └──────────────────────────────────────────────────────────────┘

  Conversión a binario (lo que recibe la CPU):
  ┌──────────────────────────────────────────────────────────────┐
  │ Tecla: 'ñ'   Código: 241 (0xF1)   Unicode: U+00F1            │
  │ Binario: 1111 0001                                           │
  │ Pesos:  128  64  32  16   8   4   2   1                      │
  │ Bits:     1   1   1   1   0   0   0   1                      │
  │ UTF-8: 11000011 10110001 (2 bytes) → así viaja               │
  │ CPU: recibe 1111 0001 y lo lee como 'ñ' (241)                │
  │ 'ñ'=1111 0001 · 'Ñ'=1101 0001 → cambia el bit 32             │
  └──────────────────────────────────────────────────────────────┘
  Sesión: 13 teclas · 14 bytes UTF-8 → CPU · más usada: 'espacio' (2)

  Escribe con tu teclado · Tab: mayúsculas · Enter: nueva línea
  Espacio · Retroceso/Supr · ← → Inicio/Fin · F3: bus · Esc: salir
  BUS: ·········································· [CPU]
```

## 6. Prompts utilizados (rúbrica)

Estos son los prompts que guiaron el desarrollo con el asistente de IA:

1. «Tengo esta tarea: programar un teclado alfabético en C# con botones para todas las letras, botón de mayúsculas/minúsculas, barra espaciadora, borrado y área de escritura. Además debo mostrar la conversión de las teclas a binario para la CPU.»
2. «Voy a usar GitHub Codespaces, donde no se pueden abrir ventanas de Windows Forms. Propón una versión de consola en C# que funcione con `dotnet run`.»
3. «Diseña el teclado dibujado en la consola con todas las letras (incluida la Ñ), un indicador de mayúsculas y un panel que muestre tecla → código → binario con el peso de cada bit.»
4. «Implementa el área de escritura con cursor, borrado (retroceso y suprimir) y salto de línea.»
5. «Añade la explicación de cómo la CPU interpreta el byte binario y por qué mayúscula y minúscula se diferencian en un solo bit.»
6. «Compila el proyecto, pruébalo y redacta la documentación de la entrega.»
7. «Añade algo tecnológico e innovador al teclado.»

## 7. Pasos llevados a cabo (rúbrica)

1. **Lectura del enunciado** y decisión del tipo de aplicación: consola, porque GitHub Codespaces no puede ejecutar interfaces de Windows Forms.
2. **Creación del proyecto** de consola `TecladoAlfabetico` con su archivo `.csproj` (SDK de .NET).
3. **Conversión a binario** (`CodigoBinario.cs`): carácter → código numérico → bits agrupados de 4 en 4, bytes UTF-8 y nombres legibles para teclas especiales.
4. **Lógica del teclado** (`Teclado.cs`): área de escritura con cursor, inserción normal y en mayúsculas, salto de línea, retroceso, suprimir, movimiento del cursor, registro de conversiones y telemetría.
5. **Interfaz** (`Pantalla.cs`): marcos, teclado dibujado con todas las letras y la Ñ, indicador MAYÚS, panel de binario con pesos de bits, UTF-8, telemetría, bus de datos animado y ayuda.
6. **Programa principal** (`Program.cs`): bucle que dibuja la pantalla, lee las teclas con `Console.ReadKey`, las traduce a acciones y lanza la animación del bus.
7. **Pruebas**: compilación y ejecución de pruebas automáticas de escribir, borrar, mover el cursor, mayúsculas, Ñ, UTF-8 y conversión a binario.
8. **Mejoras tecnológicas**: codificación UTF-8 real, animación del bus de datos (F3) y contadores de la sesión.
9. **Documentación** de la entrega (este archivo).

## 8. Entrega en Drive

1. Sube a tu carpeta de Drive la carpeta del **Teclado** y la de la **Calculadora Básica** anterior.
2. Clic derecho en la carpeta → **Compartir** → acceso «Cualquier persona con el enlace».
3. Copia el enlace y pégalo en la entrega de la tarea, junto con este documento.

> Nota: el enlace de Drive lo tienes que crear tú desde tu cuenta; no se puede generar desde este proyecto.
