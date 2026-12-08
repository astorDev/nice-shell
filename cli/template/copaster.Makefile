PROJECT ?= ProjectName
MODULE ?= ModuleName

in-output:
	replace ProjectName $(PROJECT)
	replace project-name `kebabed $(PROJECT)`
	replace ModuleName $(MODULE)
	replace module-name `kebabed $(MODULE)`
	rm -rf copaster.Makefile

in-caller:
	replace --folder $(OUTPUT) path/to/cli $(OUTPUT)
	cp $(OUTPUT)/`kebabed $(MODULE)`-cli-nuget.yaml .github/workflows/`kebabed $(MODULE)`-cli-nuget.yaml
	rm -rf $(OUTPUT)/`kebabed $(MODULE)`-cli-nuget.yaml
	dotnet sln add $(OUTPUT) --in-root