set -euo pipefail

npx changeset status

npx changeset version || true

if [ -n "$(git status --porcelain)" ]; then
  git add -A
  git commit -m "chore: version packages"
  npx changeset tag
  git push --follow-tags
else
  echo "No version changes to commit. Skipping tag/push."
fi