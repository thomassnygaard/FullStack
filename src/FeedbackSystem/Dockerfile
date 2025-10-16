FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /app

COPY *.sln .

# Copt main api
COPY FeedbackSystem.Api/FeedbackSystem.Api.csproj FeedbackSystem.Api/

# Copy analytics module
COPY FeedbackSystem.Modules.Analytics.Api/FeedbackSystem.Modules.Analytics.Api.csproj Post.Modules.Analytics.Api/
COPY FeedbackSystem.Modules.Analytics.Core/FeedbackSystem.Modules.Analytics.Core.csproj Post.Modules.Analytics.Core/

# Copy comment module
COPY FeedbackSystem.Modules.Comment.Api/FeedbackSystem.Modules.Comment.Api.csproj FeedbackSystem.Modules.Comment.Api/
COPY FeedbackSystem.Modules.Comment.Core/FeedbackSystem.Modules.Comment.Core.csproj FeedbackSystem.Modules.Comment.Core/

# Copy devops module
COPY FeedbackSystem.Modules.DevOps.Api/FeedbackSystem.Modules.DevOps.Api.csproj FeedbackSystem.Modules.DevOps.Api/
COPY FeedbackSystem.Modules.DevOps.Core/FeedbackSystem.Modules.DevOps.Core.csproj FeedbackSystem.Modules.DevOps.Core/

# Copy feedback module
COPY FeedbackSystem.Modules.Feedback.Api/FeedbackSystem.Modules.Feedback.Api.csproj FeedbackSystem.Modules.Feedback.Api/
COPY FeedbackSystem.Modules.Feedback.Core/FeedbackSystem.Modules.Feedback.Core.csproj FeedbackSystem.Modules.Feedback.Core/

# Copy image module
COPY FeedbackSystem.Modules.Image.Api/FeedbackSystem.Modules.Image.Api.csproj  FeedbackSystem.Modules.Image.Api/
COPY FeedbackSystem.Modules.Image.Core/FeedbackSystem.Modules.Image.Core.csproj FeedbackSystem.Modules.Image.Core/

# Copy notification module
COPY FeedbackSystem.Modules.Notification.Api/FeedbackSystem.Modules.Notification.Api.csproj  FeedbackSystem.Modules.Notification.Api/
COPY FeedbackSystem.Modules.Notification.Core/FeedbackSystem.Modules.Notification.Core.csproj FeedbackSystem.Modules.Notification.Core/

# Copy rating module
COPY FeedbackSystem.Modules.Rating.Api/FeedbackSystem.Modules.Rating.Api.csproj  FeedbackSystem.Modules.Rating.Api/
COPY FeedbackSystem.Modules.Rating.Core/FeedbackSystem.Modules.Rating.Core.csproj FeedbackSystem.Modules.Rating.Core/

# Copy user module
COPY FeedbackSystem.Modules.User.Api/FeedbackSystem.Modules.User.Api.csproj  FeedbackSystem.Modules.User.Api/
COPY FeedbackSystem.Modules.User.Core/FeedbackSystem.Modules.User.Core.csproj FeedbackSystem.Modules.User.Core/

# Copy shared module
COPY FeedbackSystem.Shared.Abstractions/FeedbackSystem.Shared.Abstractions.csproj FeedbackSystem.Shared.Abstractions/
COPY FeedbackSystem.Shared.Infrastructure/FeedbackSystem.Shared.Infrastructure.csproj FeedbackSystem.Shared.Infrastructure/

COPY . .
WORKDIR /app/FeedbackSystem.Api/
RUN dotnet build -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

# Build the final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:7.0
EXPOSE 80
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FeedbackSystem.Api.dll"]