# 🎫 Tickets API - Prueba Técnica Back End #2

API RESTful en **.NET 8 + EF Core + SQL Server** para la gestión de tickets.  

---

## 🚀 Tecnologías utilizadas
- [.NET 8](https://dotnet.microsoft.com/)
- [Entity Framework Core](https://learn.microsoft.com/ef/core/)
- [SQL Server en Docker](https://hub.docker.com/_/microsoft-mssql-server)
- [Swagger](https://swagger.io/) para documentación

---

## ⚙️ Requisitos previos
Antes de comenzar, asegúrate de tener instalado:
- [Git](https://git-scm.com/)
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/)

---

## 📥 Instalación y ejecución en local

### 1. Clonar el repositorio
```bash
git clone https://github.com/tu-usuario/tickets_back.git
cd tickets_back
```
### 2. Levantar SQL Server en Docker
```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=Your_password123" `
   -p 1433:1433 --name sqlserver -d mcr.microsoft.com/mssql/server:2022-latest
```
## 4. Aplicar migraciones
```bash
dotnet ef database update
```
## 5. Ejecutar el proyecto
```bash
dotnet run
```
```bash
La API quedará corriendo en:
Swagger UI: https://localhost:5001/swagger
Base URL: https://localhost:5001/api/Ticket
```