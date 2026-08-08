# SIMULACIÓN PASO PEATONAL (WinForms .NET 8)

Un simulador gráfico interactivo en 2D desarrollado en **C#** y **Windows Forms (.NET 8)** para Visual Studio 2022. La aplicación simula el flujo de tráfico de una intersección urbana con paso peatonal (zebra), con movimiento fluido de actores (carro, autobús, peatón) y un sistema automático de detección de colisiones con animaciones de explosión y sonido.

---

## 🚀 Características del Proyecto

- **Escenario Completo Integrado**: Construido enteramente usando componentes de diseño nativos (`Panel`), representando aceras detalladas, carretera de asfalto gris, doble línea central amarilla de señalización, paso de cebra blanco (paso peatonal) y áreas verdes.
- **Doble Buffer (Double Buffering)**: Renderizado optimizado a nivel de hardware para evitar parpadeos (flicker) y lograr animaciones suaves de 50 FPS.
- **Programación Orientada a Objetos**: Separación limpia de lógica y UI, siguiendo principios SOLID y buenas prácticas de desarrollo Microsoft.
- **Recursos Auto-Generados**: Los recursos de imagen (`carro.png`, `bus.png`, `persona.png`, `accidente.png`) se generan y dibujan programáticamente con vectores de alta calidad en GDI+ si no se detectan en el sistema, haciendo el proyecto 100% autónomo y portable.
- **Efectos de Sonido Integrados**: Empleo de `SystemSounds` para reproducir sonido de choque nativo sin dependencias externas.

---

## 🛠️ Tecnologías Empleadas

- **Lenguaje**: C# 12
- **Framework**: .NET 8.0 (Windows Forms)
- **IDEs Soportados**: Visual Studio 2022 / JetBrains Rider
- **Librerías externas**: Ninguna (Cero dependencias)

---

## 📁 Estructura de Archivos

```text
PASO_PEATONAL/
├── Resources/
│   ├── carro.png         # Dibujo de vehículo rojo deportivo (vista superior)
│   ├── bus.png           # Dibujo de autobús de pasajeros amarillo (vista superior)
│   ├── persona.png       # Dibujo de peatón con ropa y cabello (vista superior)
│   └── accidente.png     # Gráfico de explosión de alto impacto 2D
├── Program.cs            # Punto de entrada de la aplicación
├── FormPrincipal.cs      # Lógica de simulación, timers y colisiones
├── FormPrincipal.Designer.cs # Diseño y disposición matemática de los controles (16 Panels, 4 PictureBox)
├── FormPrincipal.resx    # Recursos XML del formulario
├── PasoPeatonal.csproj   # Archivo de configuración del proyecto .NET 8
└── README.md             # Documentación técnica
```

---

## 🚦 Reglas de la Simulación

1. **Movimiento del Carro**: Comienza en la parte inferior del carril derecho de la carretera vertical y avanza hacia arriba de manera constante. Se detiene automáticamente tras completar un recorrido exacto de 198 ticks.
2. **Movimiento del Autobús**: Comienza en el extremo izquierdo de la carretera horizontal y avanza hacia la derecha. Se detiene de manera segura al alcanzar un recorrido de 500 ticks.
3. **Movimiento del Peatón**: Comienza en la acera norte y desciende a través de las franjas blancas del paso de cebra a paso moderado.
4. **Detección de Choque (Colisión)**: En cada tick del procesador, se verifica geométricamente la intersección de los contornos del carro y del autobús. Al colisionar:
   - Se detienen todos los movimientos (timers).
   - Se ocultan el carro y el autobús.
   - Se dibuja una explosión en las coordenadas exactas de la intersección.
   - Se emite una alerta sonora del sistema (`SystemSounds.Hand`).

---

## 💻 Instrucciones de Ejecución

1. Abre **Visual Studio 2022**.
2. Selecciona **"Abrir un proyecto o una solución"** y elige el archivo `PasoPeatonal.csproj` ubicado en esta carpeta.
3. Asegúrate de tener instalado el SDK de .NET 8.
4. Presiona el botón **Iniciar (F5)** para compilar y ejecutar inmediatamente.

---

## 🛠️ Desarrollo Profesional y Arquitectura

El diseño aplica extensamente las características estéticas de Windows Forms de nueva generación, organizando la interfaz en base a los siguientes componentes:
- **16 Paneles**: 4 esquinas de césped, 4 aceras limítrofes, 2 líneas divisorias de carril amarillas, y 6 bandas del cruce peatonal.
- **4 PictureBox**: Canales dedicados de renderizado dinámico con transparencia nativa.
- **3 Timers de alto rendimiento**: Hilos de ejecución asíncronos simulados para la independencia de velocidades de cada actor móvil.
