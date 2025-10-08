# Инструкция по использованию MinIO с OnlyOffice

## Что добавлено

1. **MinIO контейнер** в docker-compose.yml
   - Порт 9000 - API MinIO
   - Порт 9001 - Web консоль MinIO
   - Логин: minioadmin
   - Пароль: minioadmin

2. **MinioService** - сервис для работы с MinIO
   - Загрузка файлов
   - Получение presigned URL
   - Скачивание файлов

3. **FileController** - API для работы с файлами
   - POST /api/file/upload - загрузка файла
   - GET /api/file/download/{objectName} - скачивание файла
   - GET /api/file/url/{objectName} - получение URL файла

4. **PdfViewer** - страница для загрузки и просмотра PDF
   - Загрузка PDF файла в MinIO
   - Автоматический просмотр через OnlyOffice

## Запуск

1. Запустите Docker контейнеры:
```bash
docker-compose up -d
```

2. Восстановите NuGet пакеты:
```bash
dotnet restore
```

3. Запустите приложение:
```bash
dotnet run
```

4. Откройте браузер:
   - Приложение: https://localhost:5001
   - MinIO консоль: http://localhost:9001

## Использование

1. Перейдите на страницу "PDF Viewer" в меню
2. Нажмите "Choose File" и выберите PDF файл
3. Файл автоматически загрузится в MinIO
4. OnlyOffice откроет файл для просмотра

## MinIO Web Console

Вы можете управлять файлами через веб-интерфейс MinIO:
- URL: http://localhost:9001
- Логин: minioadmin
- Пароль: minioadmin

Bucket "documents" создается автоматически при первом запуске приложения.
