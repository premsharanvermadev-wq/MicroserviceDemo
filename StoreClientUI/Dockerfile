# Stage 1: Build Angular application
FROM node:22-alpine AS build
WORKDIR /app

COPY package*.json ./
RUN npm install

COPY . .
RUN npm run build -- --configuration production

# Stage 2: Serve using Nginx
FROM nginx:1.25-alpine

# Completely remove default Nginx static files
RUN rm -rf /usr/share/nginx/html/*

# Copy built files (Handles Angular 17+ SSR/Browser output and legacy outputs)
COPY --from=build /app/dist/*/browser /usr/share/nginx/html/
COPY --from=build /app/dist/* /usr/share/nginx/html/

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]