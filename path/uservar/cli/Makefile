ARGS ?= . --name John

run:
	dotnet run -- $(ARGS)

install:
	dotnet pack -c Release
	dotnet tool install --global --source ./bin/Release NiceShell.UserPathVariable.Cli --allow-downgrade

install-from-nuget:
	dotnet tool install --global NiceShell.UserPathVariable.Cli

uninstall:
	dotnet tool uninstall --global NiceShell.UserPathVariable.Cli

reinstall:
	make uninstall || true
	make install