FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS cpp
RUN apt-get update && apt-get install -y --no-install-recommends g++
COPY compare/compare.cpp /src/compare.cpp
RUN g++ -std=c++17 -O2 /src/compare.cpp -o /compare-tool

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
RUN apt-get update && apt-get install -y --no-install-recommends python3 && rm -rf /var/lib/apt/lists/*
COPY --from=build /out .
COPY --from=cpp /compare-tool ./compare-tool
COPY checker/checker.py checker/checker.py
ENV ASPNETCORE_URLS=http://0.0.0.0:10000
ENTRYPOINT ["dotnet", "Api.dll"]
