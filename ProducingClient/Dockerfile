# Use the official Node.js image with a suitable version for building the Angular app
FROM node:18 AS build
WORKDIR /app

# Copy package.json and package-lock.json to install dependencies
COPY package*.json ./

# Install dependencies using npm ci for a clean install
RUN --mount=type=cache,target=/root/.npm npm ci

# Copy the rest of the application code
COPY . .

# Set the build environment (default: development)
ARG ENVIRONMENT=development
RUN echo "Building for environment: $ENVIRONMENT"

# Build the Angular app with the specified configuration
RUN npm run build -- --configuration=development

# Use the official Nginx image to serve the built Angular app
FROM nginx:alpine
RUN rm -rf /usr/share/nginx/html/*

# Copy the built Angular app from the build stage
COPY --from=build /app/dist/producing-client /usr/share/nginx/html

# Copy the custom Nginx configuration
COPY nginx/nginx.conf /etc/nginx/conf.d/default.conf

# Expose port 80 for the web server
EXPOSE 80

# Optional: Add a health check to verify Nginx is running
HEALTHCHECK --interval=30s --timeout=5s --start-period=5s CMD curl -f http://localhost/ || exit 1

# Start Nginx
CMD ["nginx", "-g", "daemon off;"]
