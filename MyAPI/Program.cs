/*
    STEP 1: Create the application builder.

    The builder is responsible for configuring the *capabilities* of the application
    before it starts running. Think of it as preparing the toolbox.

    This is where we register services that the app can use later, such as:
    - Controllers
    - Database contexts
    - Authentication
    - Logging
    - API documentation

    These services are stored in the dependency injection container.
*/
var builder = WebApplication.CreateBuilder(args);

/*
    STEP 2: Register services.

    Services define what features our application supports.
    Nothing is running yet - we are only declaring capabilities.

    AddControllers()
    Enables controller support. This registers everything required
    for routing, model binding, JSON serialization, and controller execution.

    AddOpenApi()
    Registers services needed to generate an OpenAPI specification
    describing the API. This is used by tools that explore or document the API.
*/
builder.Services.AddControllers();
builder.Services.AddOpenApi();

/*
    STEP 3: Build the application.

    The builder converts the configured services into a runnable web application.

    After this point we stop configuring capabilities and start defining
    how HTTP requests will be processed.

    Express comparison:
    This is roughly equivalent to creating the Express app instance.

        const app = express();
*/
var app = builder.Build();

/*
    STEP 4: Configure the HTTP request pipeline.

    The pipeline defines how incoming HTTP requests move through the system.

    Each middleware can:
    - inspect the request
    - modify it
    - stop the request
    - pass it to the next middleware

    Order matters because requests flow through the pipeline
    in the exact order defined here.
*/

/*
    MapOpenApi()

    This exposes the OpenAPI document endpoint, but only in development.

    The environment check prevents this endpoint from being available
    in production, where API documentation might be restricted.
*/
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

/*
    UseHttpsRedirection()

    Middleware that intercepts HTTP requests and redirects them to HTTPS.

    This only applies if the application is running with an HTTPS profile
    (for example: `dotnet run --launch-profile https`).
    (the profiles can be seen in Properties/launchSettings.json)

    If you run the application using the HTTP profile (default), then this middleware has nothing to redirect to and will effectively do nothing.

    Example redirect:

        http://localhost:5000/api/products
        -> redirected to
        https://localhost:5001/api/products
*/
app.UseHttpsRedirection();

/*
    UseAuthorization()

    Middleware responsible for enforcing authorization rules.

    If an endpoint requires authorization (for example using [Authorize]),
    this middleware verifies whether the current user is allowed to access it.
*/
app.UseAuthorization();

/*
    MapControllers()

    Connects controller routes to the pipeline.

    When a request matches a controller route, ASP.NET executes
    the corresponding controller action.

    Without this line, controller classes would exist but no requests
    would ever reach them.
*/
app.MapControllers();

/*
    STEP 5: Start the web server.

    The application begins listening for incoming HTTP requests.
    Kestrel (the built-in ASP.NET web server) handles the actual network traffic.
*/
app.Run();