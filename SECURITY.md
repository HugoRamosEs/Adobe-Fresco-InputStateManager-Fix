# Security policy

## Supported versions

Only the latest release receives security fixes.

## Report a vulnerability

Use **Security > Report a vulnerability** in this repository. Do not open a public issue.

## What FrescoFix can access

- It runs with your user rights and never asks for administrator rights.
- It writes only to the memory of processes named `Fresco`, and only to the instructions described in [How it works](docs/how-it-works.md).
- It runs only when Fresco opens, from a scheduled task of your user, and then closes.
- It connects only to GitHub, to look for a new version each time that Fresco opens and to download it if you accept. It sends no data about you or your drawings.
- It installs an update only if its SHA-256 hash matches the one published in the same release.
