# Copilot Instructions

## General Guidelines
- Use a unique architecture with a single controller, service, and generic database access.
- Implement generics and reflection in your code.
- Avoid using MediatR for handling requests.
- Prioritize improving API documentation, including controller descriptions, possible responses, and detailed information in Swagger/OpenAPI.
- Ensure that partial updates retain the original values of properties that are not sent.
- Validate unknown properties in PUT requests and return an error instead of ignoring them.

## Code Style
- Follow specific formatting rules.
- Adhere to naming conventions.

## Project-Specific Rules
- Custom requirement A
- Custom requirement B
- When executing the test plan, ensure that the results are documented as a timeline by iteration, indicating what failed and how it was resolved in the next iteration. Additionally, ensure that the results are logged in a dedicated log file and that the project is explicitly launched, making its execution state visible.