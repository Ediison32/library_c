## Arquitectura  MVC
-   Modelo vista controlador
- Modelo : clases, objetos, donde estan los atributos => data
- Vista :  Plantilla --> HTML; Rize -->  lenguaje para utilizar la plantilla html
- Controlador: http request --> peticiones => usuarios
- ASP --> crear paginas web,
## ejecutar comando
- dotnet new mvc -n nameProyect   ==> crea un nuevo archivo completo de mvc
- dotnet new gitignore


## conexion db

- 1 INSTALAR  :: dotnet add package microsoft.EntityFrameworkCore
- 2 INSTALAR  :: dotnet add package microsoft.EntityFrameworkCore.design
-  3 INSTALAR  :: dotnet add package Pomelo.EntityFrameworkCore.Mysql
-  4  INSTALAR  :: dotnet tool install --global dotnet-ef
- Verificar que este importando Entity
- Configuraciones para la variable de entorno y traer la configuracion de la db
- para finalizar necesitamos ejeccutar los siguientes comando para crear la migracion y para crear la db en la base de datos }
-  dotnet ef migrations add InitialCreate
- dotnet ef database update

## ejercicio:

    - clerar una clase llamada  modelo 
    - asociar un cliente a un producto  en la 