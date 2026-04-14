# ZenDesk Labs — Frontend

Angular 21 SPA for the ZenDesk Labs product catalogue. Communicates with the [Products.API backend](../zendesk-backend/README.md) over REST using JWT Bearer authentication.

---

## Table of Contents

- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Proxy Configuration](#proxy-configuration)
- [Running Tests](#running-tests)
- [Build](#build)

---

## Tech Stack

| Dependency | Version |
|-----------|---------|
| Angular | 21 |
| Angular Material + CDK | 21 |
| RxJS | 7.8 |
| TypeScript | 5.9 |

---

## Project Structure

```
src/app/
├── core/            # Singleton services, HTTP interceptors, guards
├── features/
│   ├── auth/        # Login page · token service
│   └── products/    # Product list · create form · colour filter
└── shared/          # Reusable components, pipes, directives
```

---

## Prerequisites

| Tool | Version |
|------|---------|
| [Node.js](https://nodejs.org/) | 18+ |
| [Angular CLI](https://angular.dev/tools/cli) | 21+ |

Install the CLI globally if needed:

```bash
npm install -g @angular/cli
```

---

## Getting Started

```bash
npm install
ng serve
```

The app runs at `http://localhost:4200`. Start the backend first so the API calls resolve — see the [backend README](../zendesk-backend/README.md#getting-started).

---

## Proxy Configuration

`proxy.conf.json` forwards all `/api/*` requests to the backend during development:

```json
{
  "/api": {
    "target": "http://localhost:5000",
    "secure": false
  }
}
```

This is wired into `ng serve` via `angular.json`, so no manual CORS setup is needed locally.

---

## Running Tests

```bash
ng test
```

Uses [Vitest](https://vitest.dev/) as the test runner.

---

## Build

```bash
ng build
```

Compiled output is written to `dist/`. The production build applies tree-shaking, minification, and differential loading for optimal performance.
