#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY ["SharedService/SharedService.csproj", "SharedService/"]
RUN dotnet restore "SharedService/SharedService.csproj"
COPY . .
WORKDIR "/src/SharedService"
RUN dotnet build "SharedService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SharedService.csproj" -c Release -o /app/publish /p:UseAppHost=false


# Use the official Oracle Database image from Oracle Container Registry
FROM container-registry.oracle.com/database/enterprise:19.3.0.0 AS oracle
# Set the required environment variables for Oracle DB
ENV ORACLE_SID=ORCLCDB
ENV ORACLE_PDB=HRMS_DB
ENV ORACLE_USERNAME=db_user
ENV ORACLE_PWD=db_user_pass
# Set the working directory in the Oracle DB container
WORKDIR /home/oracle
# Copy the output from the .NET Core build to the Oracle container
COPY --from=build /app/out ./app
# Set up any additional configurations for your application with Oracle DB
# ...
# Expose the necessary ports for Oracle DB (1521 by default)
EXPOSE 1521

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SharedService.dll"]