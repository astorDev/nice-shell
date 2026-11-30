PROJECT ?= ProjectName
MODULE ?= ModuleName

in-output:
	replace --all-cases ProjectName $(PROJECT)
	replace --all-cases ModuleName $(MODULE)
	rm -rf copaster.Makefile

in-caller:
	replace --all-cases path/uservar/cli $(OUTPUT)
	cp $(OUTPUT)/`kebabed $(MODULE)`-cli-nuget.yaml .github/workflows/`kebabed $(MODULE)`-cli-nuget.yaml
	rm -rf $(OUTPUT)/`kebabed $(MODULE)`-cli-nuget.yaml
	dotnet sln add $(OUTPUT) --in-root