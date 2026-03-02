📖 CURSMANAGER - Sistema de Gestión Parroquial y Catequesis
Cursmanager es una plataforma web desarrollada en ASP.NET Core MVC y Entity Framework Core, diseñada específicamente para digitalizar y simplificar la gestión de alumnos, catequistas, sacramentos y asistencia en una parroquia o centro educativo religioso.

🚀 1. REQUISITOS PREVIOS
Dependiendo de cómo vayas a ejecutar el proyecto, necesitarás:

Para desarrollo tradicional:

.NET SDK (Recomendado .NET 8 o superior).

Visual Studio 2022 (o VS Code con extensiones de C#).

SQL Server (Express o LocalDB).

Para despliegue mediante contenedores (Recomendado):

Docker (Docker Desktop en Windows/Mac o Docker Engine en Linux).

Docker Compose.

🐳 2. DESPLIEGUE CON DOCKER (Producción / Testing)
La forma más rápida y limpia de levantar la aplicación junto con su base de datos es utilizar Docker.

Paso 1: Clonar el repositorio
Descarga el código fuente y abre una terminal en la carpeta raíz del proyecto (donde se encuentra el archivo docker-compose.yml).

Paso 2: Configurar variables de entorno (Opcional)
Revisa el archivo docker-compose.yml o el archivo .env (si existe) para asegurarte de que las contraseñas de la base de datos SQL Server y los puertos expuestos son los correctos para tu entorno.

Paso 3: Construir y levantar los contenedores
Ejecuta el siguiente comando en tu terminal:

docker-compose up -d --build

Nota: Esto descargará las imágenes necesarias (ASP.NET y SQL Server), compilará el código, aplicará las migraciones a la base de datos automáticamente (si está configurado en el inicio de la app) y dejará el sistema corriendo en segundo plano.

Paso 4: Acceder a la aplicación
Abre tu navegador y dirígete a http://localhost:8080 (o el puerto que hayas configurado en tu Docker Compose). Para detener la aplicación, simplemente ejecuta docker-compose down.

⚙️ 3. INSTALACIÓN LOCAL (Modo Desarrollo)
Si prefieres trabajar con Visual Studio sin Docker:

Abre Cursmanager.sln con Visual Studio.

Comprueba la cadena de conexión (DefaultConnection) en el archivo appsettings.json para que apunte a tu SQL Server local.

Abre la "Consola del Administrador de Paquetes" y ejecuta: Update-Database para crear las tablas.

Pulsa F5 para compilar y ejecutar.

👑 4. PRIMEROS PASOS (Configuración Inicial)
La primera vez que arranques el sistema en un entorno nuevo, debes establecer la configuración base:

Registrar al Administrador: Ve a la pantalla de registro y crea el primer usuario. Desde la base de datos, asígnale el rol de Admin.

Crear el Curso Activo: Inicia sesión, ve a "Cursos" y crea el año escolar actual (Ej: "2025/2026"). ¡Importante! Marca la casilla "Activo". El sistema desactivará automáticamente cualquier curso anterior.

Crear Etapas y Aulas: Da de alta las etapas (Ej: "1º Comunión", "Confirmación") y los espacios físicos de la parroquia.

📘 5. MANUAL DE USUARIO
El sistema tiene un comportamiento dinámico basado en el rol del usuario que inicia sesión (gracias al filtrado global en la base de datos).

👨‍💻 Perfil Administrador / Párroco
Tiene visión global de toda la parroquia. Sus funciones principales son:

Gestión de Personal: Dar de alta a nuevos usuarios y asignarles el rol de Catequista.

Diseño del Curso: Crear las Clases asignando un Nombre, Curso, Aula, Etapa y elegir qué Catequista es el Tutor de ese grupo.

Matriculación Masiva: Desde la vista de un Curso, usar el botón de matricular para añadir a decenas de niños a la vez a una etapa concreta.

Ficha del Alumno (Expediente): Puede ver el historial académico completo de un niño, sus contactos, y su registro histórico de Sacramentos.

🙋‍♂️ Perfil Catequista (Profesor)
Su interfaz está simplificada para el día a día. Solo ve la información que le pertenece:

Mis Clases: Al entrar, verá tarjetas grandes con los grupos que le ha asignado el Administrador para el curso actual.

Calendario de Sesiones: Dentro de su clase, puede programar las sesiones. El sistema calcula la hora y duración.

Pasar Lista: Una vez creada la sesión, un botón le lleva a la pantalla de Pasar Lista con interruptores fáciles de usar desde el móvil.

🛠️ 6. ARQUITECTURA TÉCNICA
Seguridad de Datos: El proyecto usa HasQueryFilter en el ApplicationDbContext. Esto garantiza que un Catequista jamás podrá ver, editar o borrar clases, sesiones o asistencias de otro compañero.

Borrado Lógico (Soft Delete): Las entidades principales incluyen la propiedad IsDeleted. Al eliminar un alumno, se oculta en lugar de borrarse físicamente de la base de datos.

Contenedores: Infraestructura dockerizada lista para desplegar en cualquier VPS o servicio cloud.