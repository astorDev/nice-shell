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

smoke:
	@set -e; test_path=$$(mktemp -d); trap 'dotnet run -- remove "$$test_path" >/dev/null 2>&1 && rmdir "$$test_path"' EXIT; PATH="$$test_path:$$PATH" dotnet run -- ensure "$$test_path"; if make -C ../.. search-fresh SEARCH="$$test_path" >/dev/null 2>&1; then echo "An existing PATH entry was unnecessarily persisted"; exit 1; fi; dotnet run -- ensure "$$test_path"; PATH="$$test_path:$$PATH" dotnet run -- ensure "$$test_path"; make -C ../.. search-fresh SEARCH="$$test_path"; dotnet run -- remove "$$test_path"; if make -C ../.. search-fresh SEARCH="$$test_path" >/dev/null 2>&1; then echo "Removed path is still present in a fresh zsh"; exit 1; fi