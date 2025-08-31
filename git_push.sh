#!/usr/bin/env bash
# Usage: ./git_push.sh <github_user> <repo_name>
USER=$1
REPO=$2
if [ -z "$USER" ] || [ -z "$REPO" ]; then
  echo "Usage: ./git_push.sh <github_user> <repo_name>"
  exit 1
fi
git init
git add .
git commit -m "Turbo Tuga 3D - ready scenes and build scripts"
git branch -M main
# expects GITHUB_TOKEN env var
if [ -z "$GITHUB_TOKEN" ]; then
  echo "Set GITHUB_TOKEN env var with a personal access token that has repo scope."
  exit 1
fi
git remote add origin https://$GITHUB_TOKEN@github.com/$USER/$REPO.git
git push -u origin main
