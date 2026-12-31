# AEROLINEA

Aplicación de escritorio que simula la compra de boletos y la selección de asientos para un vuelo de **Torreón a CDMX**. Está desarrollada en C# con Windows Forms.

> Proyecto de práctica. No está afiliado a Aeroméxico ni realiza compras o cobros reales.

## Funcionalidades

- Selección de clase y de asiento en un mapa visual.
- Los asientos vendidos se marcan en rojo y se deshabilitan.
- Aviso cuando se agotan los asientos de una clase.
- Pago en efectivo o con tarjeta (simulado).
- Generación del boleto con los datos del pasajero, el vuelo y el costo.
- Reloj en tiempo real con las horas de salida y llegada.

## Clases y precios

| Clase | Asientos | Precio base |
|-------|----------|-------------|
| A     | 8        | $3,000      |
| B     | 12       | $2,300      |

Al precio base se le suma un 13 % de cargo. Si se paga con tarjeta, se agrega además un 5 % sobre el precio base.

## Requisitos

- Windows
- Visual Studio 2019 o posterior, con la carga de trabajo **Desarrollo de escritorio de .NET**
- .NET Framework 4.7.2

## Instalación y ejecución

1. Clona el repositorio:

   ```bash
   git clone https://github.com/mag-erick/AEROLINEA.git
   ```

2. Abre el archivo `AEROLINEA_232310094.sln` en Visual Studio.
3. Presiona `F5` para compilar y ejecutar.

## Uso

1. En la pestaña **COMPRAR BOLETO**, escribe el número de INE (solo dígitos) y el nombre del pasajero. El correo electrónico es opcional.
2. Elige la clase y un asiento disponible.
3. Selecciona la forma de pago y presiona **COMPRAR BOLETO**.
4. Consulta el boleto en la pestaña **BOLETO**. Ahí, **IMPRIMIR BOLETO** vuelve a mostrarlo en la lista (no lo envía a una impresora) y **LIMPIAR** vacía la lista.

## Comportamiento del vuelo

El vuelo sale 5 minutos después de abrir la aplicación y la llegada se calcula 2 horas después. Al llegar la hora de salida, se muestra un aviso y la aplicación se reinicia para el siguiente vuelo.

Los datos se guardan solo en memoria, por lo que las ventas se pierden al reiniciar o cerrar la aplicación.

## Estructura del código

| Archivo       | Descripción                                        |
|---------------|----------------------------------------------------|
| `Form1.cs`    | Interfaz y lógica de compra                        |
| `Boleto.cs`   | Clase con los datos del boleto                     |
| `Pasajero.cs` | Clase con los datos del pasajero                   |
| `Program.cs`  | Punto de entrada de la aplicación                  |

## Autor

[mag-erick](https://github.com/mag-erick)](https://github.com/mag-erick)
