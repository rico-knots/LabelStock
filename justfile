  set default-list := true

migrate name:
	dotnet ef migrations add {{name}} --project LabelStock.Core
	
run
	dotnet run --project LabelStock.Desktop
	 
