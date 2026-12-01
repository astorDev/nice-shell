MODULE ?= CliWrap
COMMAND ?= Run

lib-n-play:
	dotnet new classlib -n NiceShell.$(MODULE) -o `kebabed $(MODULE)/lib`
	dotnet new cli-play -n NiceShell.$(MODULE) -o `kebabed $(MODULE)/play`
	dotnet add `kebabed $(MODULE)/play` reference `kebabed $(MODULE)/lib`
	make -C `kebabed $(MODULE)/play` -f copaster.Makefile COMMAND=$(COMMAND)
	dotnet sln add `kebabed $(MODULE)/play` --in-root
	make -C `kebabed $(MODULE)/play` test

new-cli:
	dotnet new cli -n NiceShell.$(MODULE) -o $(OUTPUT)/cli
	copaster-magic $(OUTPUT)/cli --project=NiceShell --module=$(MODULE)

lib:
	dotnet new lib -n NiceShell.$(MODULE) -o $(OUTPUT)/lib
	copaster-magic $(OUTPUT)/lib --project=NiceShell --module=$(MODULE)

feature-branch:
	git switch --create $(BRANCH)

pr:
	test "$$(git default-branch)" != "$$(git branch --show-current)" || throw "Current branch is default ($$(git branch --show-current)). This is likely a mistake, PRs should be created from a feature branch."
	git save "$(TITLE)"
	gh pr create --title "$(TITLE)" --body "" || true
	gh pr view --web


full-pr:
	test "$$(git default-branch)" == "$$(git branch --show-current)" || throw "Current branch is NOT default ($$(git branch --show-current)). Full PR is only possible from the default branch."
	git switch --create $(BRANCH)
	git save "$(TITLE)"
	gh pr create --title "$(TITLE)" --body "" || true
	gh pr view --web

post-pr:
	git default-and-burn
	git pull

example:
	cd small && sh example.sh