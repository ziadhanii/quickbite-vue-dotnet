# syntax=docker/dockerfile:1
# QuickBite web client - Vite build served by nginx
FROM node:22-alpine AS build
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
ARG VITE_API_URL=http://localhost:8080/api
ARG VITE_IMAGE_URL=http://localhost:8080/
ENV VITE_API_URL=$VITE_API_URL
ENV VITE_IMAGE_URL=$VITE_IMAGE_URL
RUN npm run build

FROM nginx:alpine AS runtime
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
