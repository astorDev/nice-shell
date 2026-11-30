T ?= .

install-template:
	dotnet new install $(T) --force

uninstall-template:
	dotnet new uninstall NiceShell.Cli.Templates

reinstall-template:
	make uninstall-template
	make install-template

paste:
	cp -r $(T) $(T)-copy
	make -C $(T)-copy -f copaster.Makefile COMMAND=TestName

clean:
	rm -rf $(T)-copy