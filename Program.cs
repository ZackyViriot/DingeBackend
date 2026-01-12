using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using Google.Cloud.Firestore.V1;
using Dinge.Services;
using Dinge.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// Load credential ONCE
var credential = GoogleCredential.FromFile("firebase-credentials.json");

// Initialize Firebase
FirebaseApp.Create(new AppOptions
{
    Credential = credential
});

// Build Firestore client using SAME credential
var firestoreClient = new FirestoreClientBuilder
{
    Credential = credential
}.Build();

// Register FirestoreDb
builder.Services.AddSingleton(
    FirestoreDb.Create("dinge-2b9b6", firestoreClient)
);

builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
