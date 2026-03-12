# Graphics — приложение на Avalonia UI

Кроссплатформенное десктопное приложение на C# с использованием [Avalonia UI](https://avaloniaui.net/).

## Требования

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Запуск

Из папки проекта (`Graphics/`):

```bash
cd Graphics
dotnet restore
dotnet run
```

Из корня репозитория (где лежит `Graphics.sln`):

```bash
dotnet run --project Graphics
```

## Сборка

Из папки проекта: `dotnet build`

Из корня репозитория: `dotnet build Graphics.sln`

## Публикация (один исполняемый файл)

```bash
dotnet publish -c Release -r win-x64 --self-contained
```

Исполняемый файл будет в `bin/Release/net8.0/win-x64/publish/`.

## Структура проекта

- `App.axaml` / `App.axaml.cs` — точка входа приложения и стили
- `MainWindow.axaml` / `MainWindow.axaml.cs` — главное окно
- `Program.cs` — конфигурация и запуск Avalonia

## Платформы

Avalonia поддерживает Windows, macOS, Linux. Для сборки под другую ОС укажите соответствующий RID, например:

- `win-x64`, `win-arm64`
- `osx-x64`, `osx-arm64`
- `linux-x64`, `linux-arm64`
