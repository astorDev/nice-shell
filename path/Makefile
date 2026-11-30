lines:
	echo $$PATH | tr ':' '\n'

search:
	echo $$PATH | tr ':' '\n' | grep '$(SEARCH)'

search-fresh:
	zsh -lic 'echo $$PATH | tr ":" "\n" | grep "$(SEARCH)"'

source:
	grep -rsn '$(SEARCH)' /etc/paths /etc/paths.d /etc/zshenv /etc/zprofile /etc/zshrc ~/.zshenv ~/.zprofile ~/.zshrc ~/.zlogin || true