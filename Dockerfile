# Stage 1: Build the Vue application
FROM node:lts-alpine AS build-stage
WORKDIR /app
COPY package*.json ./
RUN npm install
COPY . .
RUN npm run build

# Stage 2: Serve the application with http-server on an Alpine image
FROM node:lts-alpine
WORKDIR /app

# Install http-server globally
RUN npm install -g http-server

# Copy the built application from the build-stage to the current image
COPY --from=build-stage /app/dist /app/dist

# Declare the port that the application inside the container will run on
EXPOSE 3000

# Command to run the http-server, serving the 'dist' directory, on port 3000
ENTRYPOINT [ "http-server", "dist" ]
CMD [ "-p", "3000" ] 