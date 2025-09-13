# 빌드 스테이지
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

# 프로젝트 파일 복사 및 복원
COPY *.csproj ./
RUN dotnet restore

# 소스 코드 복사 및 빌드
COPY . ./
RUN dotnet publish -c Release -o out

# 런타임 스테이지
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/out ./

# 포트 설정 (HTTP: 8080)
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# 애플리케이션 실행
ENTRYPOINT ["dotnet", "GisApi.dll"]