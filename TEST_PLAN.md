# Plan de pruebas - CRUD genérico

## Objetivo
Validar casos de uso, edge cases, errores y confirmar uso de `Result Pattern` en el manejo de respuestas.

---

## Fase 1 - Auditoría de `Result Pattern` (ejecutada)

### Criterios
Se considera implementado si:
1. Existe `Result` o `Result<T>` con `IsSuccess/IsFailure`.
2. Los servicios devuelven `Result<T>`.
3. El controller convierte `Result` a `IActionResult`.

### Resultado actual
- Existe `Shared/Results/Result.cs` con `Result` y `Result<T>`.
- `IEntityService<T>` y `GenericEntityService<T>` devuelven `Result`.
- `GenericEntityController` mapea fallas por `ErrorCode` a `400/404/500`.

**Conclusión:** actualmente **SÍ** se está usando `Result Pattern`.

---

## Fase 2 - Casos funcionales CRUD (manual/integración)

### Entidades
- `Categoria`
- `Sucursal`
- `Producto`

### 2.1 Categoria
1. `POST /api/entity/Categoria` body válido -> `201`.
2. `GET /api/entity/Categoria` -> `200`, `count >= 1`.
3. `GET /api/entity/Categoria/{id}` existente -> `200`.
4. `PUT /api/entity/Categoria/{id}` válido -> `200`.
5. `DELETE /api/entity/Categoria/{id}` -> `204`.
6. `GET /api/entity/Categoria/{id}` eliminado -> `404`.

### 2.2 Sucursal
1. `POST` válido -> `201`.
2. `GET all` -> `200`.
3. `PUT` válido -> `200`.
4. `DELETE` -> `204`.

### 2.3 Producto
1. `POST` válido con `CategoriaId` existente -> `201`.
2. `GET all` -> `200`.
3. `PUT` válido -> `200`.
4. `DELETE` -> `204`.

---

## Fase 3 - Validaciones y errores

### Validaciones de negocio
1. `POST Categoria` con `codigo` vacío -> `400` + `errors.Codigo`.
2. `POST Sucursal` con `nombre` vacío -> `400`.
3. `POST Producto` con `categoriaId = 0` -> `400`.
4. `POST Producto` con `precio <= 0` -> `400`.

### Errores de recurso
1. Entidad inválida `GET /api/entity/NoExiste` -> `400`.
2. `GET /api/entity/Categoria/99999` -> `404`.
3. `PUT` sobre ID inexistente -> `404`.
4. `DELETE` sobre ID inexistente -> `404`.

### Contrato de error
Validar estructura uniforme:
- `message`
- `details` (internos)
- `errors` (validación)

---

## Fase 4 - Edge cases del endpoint genérico

1. `entityName` case-insensitive:
   - `/api/entity/sucursal`
   - `/api/entity/Sucursal`
   - `/api/entity/SUCURSAL`
2. Propiedades JSON case-insensitive:
   - `nombre`, `Nombre`, `NOMBRE`.
3. `GET` con paginación:
   - `?skip=0&take=1` -> `200`, tamaño `<= 1`.
4. Body nulo en `POST/PUT` -> `400`.
5. Tipos inválidos (`precio: "abc"`) -> `400`.

---

## Fase 5 - Soft delete

1. Crear registro.
2. Eliminar por `DELETE`.
3. Verificar que no salga en `GET all`.
4. Verificar en BD que `IsDeleted = true`.

---

## Fase 6 - Checklist de ejecución

- [x] CRUD completo `Categoria`
- [x] CRUD completo `Sucursal`
- [x] CRUD completo `Producto`
- [x] Validaciones negativas por DTO
- [x] Errores `404/400/500`
- [x] Case-insensitive para entidad
- [x] Case-insensitive para propiedades
- [x] Paginación (`skip/take`)
- [x] Soft delete funcional
- [x] Verificación `Result Pattern`
