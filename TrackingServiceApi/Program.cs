using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;
using TrackingServiceApi.DAL;
using TrackingServiceApi.Endpoints;
using TrackingServiceApi.Models;
using TrackingServiceApi.Queries;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddSingleton<IOracleSqlText, OracleSqlText>();
builder.Services.AddTransient<DapperDbConnectionFactory>();
builder.Services.AddTransient<TrackingRouteEndpoints>();
builder.Services.AddTransient<IpsEndpoints>();

var app = builder.Build();

app.MapGet("/Tracking/{trackingCode}", async ([FromRoute] string trackingCode, [FromServices] TrackingRouteEndpoints repository, [FromServices] IpsEndpoints ipsRepository) =>
{
    var result = await repository.GetAllRoutesByTrackingCodeAsync(trackingCode, ipsRepository);

    if (result == null)
        return Results.NotFound();

    return Results.Ok(result);
});

app.MapPost("/TrackingList/codeList", async ([FromBody] string[] codeList, [FromServices] TrackingRouteEndpoints repository) =>
{
    var result=await repository.GetTrackingsByItemListAsync(codeList.ToList());

    if (result == null)
        return Results.NotFound();

    return Results.Ok(result);
});

app.Run();

