# Exercise 6 — Examine a Public API

## Selected API

**JSONPlaceholder** — https://jsonplaceholder.typicode.com/

JSONPlaceholder is a public fake REST API for learning, testing, and prototyping.

## Three things its contract promises

1. It provides resources such as posts, comments, albums, photos, todos, and users.
2. It supports common HTTP methods such as GET, POST, PUT, PATCH, and DELETE.
3. It provides routes for retrieving collections, individual resources, and related resources.

## One thing I would want to know

I would want to know how long the API guarantees availability and whether it provides service-level guarantees.

## Observation

JSONPlaceholder simulates write operations. A create request can return a response as if a resource was created, but the resource is not permanently stored.
