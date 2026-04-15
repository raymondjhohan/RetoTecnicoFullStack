# Examen Fullstack

##  Backend:
Esto sirve para levantar el servidor (.NET)

Aqui se entra a la carpeta del backend
cd backend

Aqui se Ejecuta la API (levanta el servidor normalmente en http://localhost:5000)
dotnet run

Funciona correctamente
-API REST
-Autenticación JWT
-Endpoints de pedidos


## Frontend:
Aqui se levanta la aplicación React

Aqui se entra al frontend:
cd frontend

Aqui se instala todas las dependencias (React, Axios):
npm install

Aqui arranca la app web (normalmente en http://localhost:3000)
npm start

Funciona correctamente
-Pantalla de login
-Lista de pedidos

##  Login:
Son las credenciales de la prueba

Usuario: admin@test.com 
Contraseña: 123456

##  Endpoints:
Son las rutas del backend (API REST)

Sirve para iniciar sesión:
POST /auth/login

Obtiene todos los pedidos:
GET /api/pedidos
GET /api/pedidos/{id}

Crea un nuevo pedido:
POST /api/pedidos

Actualiza un nuevo pedido:
PUT /api/pedidos/{id}

Elimina un nuevo pedido:
DELETE /api/pedidos/{id}
