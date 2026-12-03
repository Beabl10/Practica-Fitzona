# Practica-Fitzona
# Inscripción en el gimnasio FitZona

**Nombre:** Britney Blanco  
**Matrícula:** 2025-3111  

## Descripción del programa

Este programa fue hecho en C# con Windows Forms para registrar las inscripciones mensuales del gimnasio FitZona. Utiliza controles `Panel` y `GroupBox` para organizar los datos del cliente, el plan seleccionado, los servicios adicionales y la forma de pago, calculando automáticamente el total a pagar.

## Datos de entrada, proceso y salida

### Datos de entrada
- **Datos del cliente:** Nombre completo, teléfono y edad (entre 14 y 80 años).
- **Plan:** Básico (RD$ 1,200), Estándar (RD$ 1,800) o Premium (RD$ 2,500).
- **Servicios adicionales:** Entrenador personal (RD$ 1,000), Casillero (RD$ 300) y Clases de spinning (RD$ 500).
- **Forma de pago:** Efectivo (5% de descuento), Tarjeta (3% de recargo) o Transferencia (sin cambio).

### Proceso
1. Se verifica que el nombre y el teléfono no estén vacíos, y que se haya elegido un plan y una forma de pago.
2. Se suma el costo del plan más los servicios adicionales marcados para obtener el subtotal.
3. Si el pago es en efectivo se calcula un 5% de descuento; si es con tarjeta se calcula un 3% de recargo; si es por transferencia no hay cambios.
4. Se calcula el total con la fórmula: `Total = Subtotal - Descuento + Recargo`.

### Datos de salida
- Subtotal
- Descuento
- Recargo
- Total a pagar

## Capturas de pantalla

### Estado inicial
<img width="1366" height="768" alt="Screenshot (223)" src="https://github.com/user-attachments/assets/cd0c68b1-d3ad-48be-b6b4-fd4653e9a76c" />


### Cálculo realizado
<img width="1366" height="768" alt="Screenshot (224)" src="https://github.com/user-attachments/assets/9ceeee01-aceb-48ed-902b-f7c6cd003a15" />
<img width="1366" height="768" alt="Screenshot (225)" src="https://github.com/user-attachments/assets/56c56e98-5337-4644-9c80-35ca55cf136c" />



### Mensaje de validación
<img width="1366" height="768" alt="Screenshot (226)" src="https://github.com/user-attachments/assets/ed38f240-5ece-4113-96ba-ae12402a4113" />

