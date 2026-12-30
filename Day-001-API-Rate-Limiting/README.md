# Day 001 – API Rate Limiting in ASP.NET Core

## Objective
Implement API rate limiting using the built-in ASP.NET Core rate limiting middleware.

## Technologies
- .NET 10
- C#
- ASP.NET Core Minimal API
- Postman

## Concepts Covered
- Fixed Window Rate Limiting
- Rate Limiting Middleware
- Endpoint-specific policies
- HTTP 429 Too Many Requests

## Implementation
- Maximum 5 requests per 30 seconds.
- Excess requests are rejected immediately.
- Products endpoint is rate limited.
- Health endpoint remains unrestricted.

## How to Run

```bash
cd RateLimiting.API
dotnet run
```

## Testing Results
Add actual Postman results and screenshots after testing.

## Real-world Use Cases
- Login attempt restrictions
- Public API protection
- Third-party API quota management
- Resource exhaustion prevention

## Production Considerations
- Per-user and per-IP rate limiting
- Distributed rate limiting
- Monitoring rejected requests

## Key Learnings
Document observations and lessons learned during implementation.