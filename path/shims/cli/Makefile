ARGS ?= generate buffer /bin/echo 

run:
	dotnet run -- $(ARGS)

smoke:
	make run ARGS="--help"
	make run
	./buffer "sending smoke..."

install:
	dotnet pack -c Release
	dotnet tool install --global --source ./bin/Release NiceShell.Shims.Cli --allow-downgrade

install-from-nuget:
	dotnet tool install --global NiceShell.Shims.Cli

uninstall:
	dotnet tool uninstall --global NiceShell.Shims.Cli

reinstall:
	make uninstall || true
	make install