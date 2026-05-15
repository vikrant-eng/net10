var builder = DistributedApplication.CreateBuilder(args);
 
builder.AddProject<Projects.pdfAPI>("pdfapi");
builder.Build().Run();

 