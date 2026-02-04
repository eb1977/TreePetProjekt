# Базовый образ для сборки
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Копируем csproj и восстанавливаем зависимости
COPY *.csproj ./
RUN dotnet restore

# Копируем остальной код
COPY . ./

# Публикуем приложение
RUN dotnet publish -c Release -o out

# Рантайм образ
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

# Копируем опубликованные файлы
COPY --from=build /app/out .

# Открываем порт
EXPOSE 80

ENTRYPOINT ["dotnet", "TreePetProjekt.dll"]