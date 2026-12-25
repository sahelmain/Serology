# Serology client

The React client uses Vite, TypeScript and Tailwind CSS. The [repository guide](../README.md) covers the .NET API and local database setup. Use fictional classroom records.

## Local development

Use Node.js 20 or 22+ and npm. Run these commands in this directory.

```sh
npm ci
export REACT_APP_API_URL=https://localhost:7214/api
npm start
```

Open [localhost on port 3000](http://localhost:3000). You can also set the API URL in a local `.env.local` file. Include the `/api` prefix and omit the trailing slash. This URL is part of the browser bundle. Keep credentials and signing keys in the API process.

## Checks and production build

- `npm test` runs the routing checks in Vitest using a simulated browser.
- `npm run build` checks TypeScript and writes the production client to `build/`.
- `npm run preview` serves the built client locally.
- `npm audit` checks the dependency tree for known advisories.

Set the API URL before building. Configure the production web server to serve `index.html` for client-side routes such as `/login` and `/register`.
