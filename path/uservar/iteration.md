- [x] Implement functionality described in the [README](README.md)
- [ ] Reproduce and fix bug of repeated addition on `~/.zprofile`

## User PATH on Unix-like systems

Persistent PATH updates on Unix-like systems are associated with the detected
shell's login startup file rather than its interactive rc file. Interactive rc
files such as `.bashrc` and `.zshrc` are not consistently read by login shells,
GUI-launched applications, or other processes that need the user's PATH. The
corresponding files are `~/.zprofile` for zsh and `~/.bash_profile` for bash
when it exists, falling back to `~/.profile`; other or unknown shells use
`~/.profile` as the portable POSIX fallback. Bash reads `~/.profile` only when
it has no `~/.bash_profile`, which explains the bash-specific selection.