# BinPackingApp

## BinPackingApp.Tests
Contains unit tests for BinPackService, the main service with most of the logic

### Run tests:
**dotnet test**

## BinPackingApp.Server
Contains Blazor web app implmentation for binpack problem (vessels and anchorage)

### Features:
- drag and drop vessels to the anchorage zone
- vessels overlap detection
- anchorage sides overlap detection
- vessel rotation on mouse double click outside anchorage
- vessel rotation on mouse double click inside anchorage (if no collision)
- overall status of vessels available to be dropped
- try again functionality

### Run application:
- **dotnet run --project .\BinPackingApp.Server\BinPackingApp.Server.csproj**
- open http://localhost:5292 
