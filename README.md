# Bài Thực Hành Backend Cơ Bản (baithuchanh4)

Kiến trúc Layered/Clean, EF Core InMemory, REST API cho `Classes` và `Students`. Controllers gọi Services; Services dùng Repositories; không truy cập `DbContext` trực tiếp từ Controller.

## Cấu trúc dự án
- src/Baithuchanh4.Domain: Entities (`Class`, `Student`)
- src/Baithuchanh4.Application: DTOs, Service & Repository interfaces, Service implementations
- src/Baithuchanh4.Infrastructure: `AppDbContext`, Repository implementations, EF InMemory
- src/Baithuchanh4.WebApi: ASP.NET Core Web API, DI, Controllers
- postman/baithuchanh4.postman_collection.json: Postman Collection

## Chạy dự án
```powershell
cd d:\baithuchanh4
dotnet build Baithuchanh4.sln
# Chạy HTTP (port 5292 theo launchSettings)
dotnet run --project src\Baithuchanh4.WebApi\Baithuchanh4.WebApi.csproj --launch-profile http
```
API sẽ lắng nghe tại: http://localhost:5292

OpenAPI (Development): http://localhost:5292/openapi/v1.json

## Endpoints
- GET /api/classes
- POST /api/classes
- GET /api/classes/{id}
- GET /api/students
- POST /api/students
- GET /api/students/{id}
- PUT /api/students/{id}
- DELETE /api/students/{id}

## Postman
Import file: `d:\baithuchanh4\postman\baithuchanh4.postman_collection.json`
- Biến `baseUrl` mặc định: `http://localhost:5292`
- Test CRUD đầy đủ theo yêu cầu.

## Ghi chú
- Dữ liệu seed: 2 lớp (CNTT1, CNTT2) được thêm khi khởi chạy.
- Kiểu ngày dùng `DateOnly` (format ISO `YYYY-MM-DD`).
