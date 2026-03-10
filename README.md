# ASP.NET Core Web API – Introduction

This project introduces **ASP.NET Core Web APIs** by building a small REST API for products.

Focus areas:

* How an ASP.NET application starts
* How **services** and **middleware** replace typical Express setup
* How **controllers** implement endpoints
* How ASP.NET represents HTTP responses
* Testing APIs using a `.http` request file

To keep the focus on ASP.NET itself, the project uses an **in-memory data store**. In the next project we will introduce **Entity Framework** and persistence.

# Running the API

Start the application:

```bash
dotnet run
```

You should see something similar to:

```
Now listening on: http://localhost:5224
```

The API is now available at:

```
http://localhost:5224
```

The included `.http` file uses this address to test endpoints.

(Install the following extension in VSCode: REST Client by Huachao Mao)

# How ASP.NET Applications Start

Everything begins in **Program.cs**.

You will see two conceptual stages there:

```
builder → configure capabilities
app     → configure request pipeline
```

In simple terms:

```
builder = what the application can do
app     = how requests flow through the application
```

The comments inside **Program.cs** walk through this step-by-step.

If you compare it to Express, it roughly maps to:

```javascript
const app = express()

app.use(...)
app.get(...)
app.listen(...)
```

ASP.NET separates **capability configuration** from the **request pipeline configuration**, but the concepts should feel familiar.

# The Middleware Pipeline

Requests move through a pipeline defined in **Program.cs**.

The comments in the file explain each step, but the important idea is that **order matters**.

Requests flow through middleware until they reach a controller action.

A simplified view of the pipeline in this project:

```
Request
 ↓
OpenAPI endpoint (development only)
 ↓
HTTPS redirection
 ↓
Authorization
 ↓
Controller routing
 ↓
Controller action
 ↓
Response
```

# Controllers

Controllers define the API endpoints.

This project contains one controller:

```
ProductsController
```

Route prefix:

```
api/products
```

Example endpoint:

```
GET /api/products
```

Each public method in a controller is called an **action**, and actions are mapped to HTTP requests using attributes like:

```
[HttpGet]
[HttpPost]
[HttpPut]
[HttpDelete]
```

These attributes define which **HTTP verb** the action responds to.

Each public method in the controller is called an **action**.

Actions correspond to HTTP endpoints.

### Note on Route Conventions (Ambient Values)

ASP.NET has a convention where parts of the route can be inferred automatically from the controller name.

For example, a common pattern is:

```
[Route("api/[controller]")]
```

With this approach, a controller named:

```
ProductsController
```

would automatically map to:

```
api/products
```

The `[controller]` token is replaced with the controller name (without the `Controller` suffix).


# In-Memory Data

Instead of using a database, the API stores products in a static list:

```csharp
static List<Product> products = ...
```

This allows us to focus on **ASP.NET behavior and HTTP responses**.

Because the list is **static**, it persists while the application is running since each request creates a new instance of the controller.

Later we will replace this with **Entity Framework and a database**.

# HTTP Responses in ASP.NET

ASP.NET actions return **ActionResults**.

These represent HTTP responses such as:

```
200 OK
404 NotFound
201 Created
204 NoContent
```

ASP.NET provides helper methods to make these responses explicit:

```
Ok(...)
NotFound()
CreatedAtAction(...)
NoContent()
```

This makes it very clear what the API is returning.

# Structured Error Responses

For validation errors this project uses **Problem Details** responses.

Example:

```csharp
return Problem(
    title: "Product already exists",
    detail: "...",
    statusCode: StatusCodes.Status400BadRequest
);
```

This produces structured JSON error responses following the **RFC 7807 standard**, which many APIs use.

# What to Pay Attention To

As you explore the project, focus on these parts:

**Program.cs**

Understand the difference between:

* configuring services
* configuring the request pipeline

The comments in the file explain each step.

**ProductsController**

Look at how:

* routes are defined
* HTTP verbs map to methods
* ActionResults represent responses
* validation is handled

**requests.http**

Use this file to test the API behavior.

Each request demonstrates a different API scenario.
