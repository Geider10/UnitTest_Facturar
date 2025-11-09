# UnitTest_Facturar

### Descripción  
Es un sistema de negocio para gestionar **clientes**, **pedidos**, **recibos** y **facturas**.  
El objetivo es aplicar **pruebas unitarias (AAA)** para validar la lógica y la consistencia del sistema.



### Características  
- Implementación de tests unitarios (validaciones, circuito, happy path)
- Gestión de entidades del negocio  
- Validaciones de consistencia de datos  
- Manejo de excepciones y datos nulos  
- Pipeline CI al subir commit (compilar, analizar y testear)




## Tecnologías  
- **C#**  
- **MSTest**  
- **POO**  


## Buenas prácticas en código  
- Documentación con XML
- Convetional Commits
- Manejo de *warnings* y de sugerencias (*hints*)  



## Validación de consistencia de datos

#### Cliente  
- No se puede agregar el mismo cliente más de una vez.  
- No se pueden tener dos clientes con el mismo código.  
- No se pueden tener dos clientes con la misma descripción.  

#### Pedido  
- La numeración de los pedidos comienza en 1 y es correlativa (sin saltos).  
- El cliente del pedido debe existir previamente.  
- Los datos del pedido deben ser consistentes con los del cliente.  
- Los renglones no pueden tener artículos repetidos.  
- Las cantidades pedidas deben tener sentido (no negativas o nulas).  
- Los artículos deben identificarse de forma unívoca según su código, descripción y precio unitario.  
- Los totales de los renglones deben calcularse correctamente.  

#### Recibo  
- La numeración de los recibos comienza en 1 y es correlativa (sin saltos).  
- El cliente del recibo debe existir previamente.  
- Los datos del recibo deben ser consistentes con los del cliente.  
- El **importeRecibo** debe ser válido (positivo y coherente con el pedido asociado).  

#### Facturar  
- El importe del pedido debe coincidir con el importe total a facturar (pedido + impuestos del cliente).  
- El cliente del pedido y del recibo deben ser el mismo.  
- Debe existir el pedido según su `numeroPedido`.  
- Debe existir el recibo según su `numeroRecibo`.  
- Antes de facturar, los datos del cliente, pedido y recibo deben ser consistentes y estar previamente registrados.  
