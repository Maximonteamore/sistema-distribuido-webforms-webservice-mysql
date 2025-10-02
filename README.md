# Proyecto Final - Sistema Web Distribuido en ASP.NET

Este proyecto fue realizado como parte del trabajo final de la tecnicatura en desarrollo de aplicaciones.

Consiste en una arquitectura distribuida que implementa un Web Service en ASP.NET y una aplicacion web cliente tambien en ASP.NET Web Forms, con una base de datos MySQL alojada en un servidor Ubuntu.

---

## Tecnologias utilizadas

- C# (.NET Framework)
- ASP.NET Web Forms
- Web Service (.asmx)
- MySQL (en Ubuntu Server)
- IIS sobre Windows Server
- Visual Studio

---

##  Arquitectura del sistema

- **Web Service (.asmx)**  
  Aplicacion ASP.NET  que implementa un Web Service que  esta desplegado en IIS en una maquina virtual con Windows Server y realiza operaciones CRUD sobre productos en la base de datos MySQL, tambien crea una carpeta llamada log en el disco C de donde se utilice donde guardar logs de errores que producen las invocaciones del metodo y tambien un log donde se registrar las invocaciones exitosa cada uno genera un archivo deferente y se ubica en la carpeta log.

- **Aplicacion Cliente Web (Web Forms)**  
  Otra aplicacion ASP.NET Web Forms que actua como cliente, consumiendo el Web Service a traves de HTTP. Incluye un formulario con `GridView`, controles para alta, baja y modificación de productos.

- **Base de datos MySQL**  
  Ubicada en una maquina virtual con Ubuntu Server. El Web Service se conecta remotamente a esta base para realizar operaciones.

---

##  Funcionalidades principales

- Listado de productos en `GridView`
- Alta de nuevos productos
- Modificacion y eliminacion
- Manejo de fechas con controles de calendario
- Comunicacion entre aplicaciones mediante Web Services SOAP
- Infraestructura distribuida en entornos virtualizados

 
 

