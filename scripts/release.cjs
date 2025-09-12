const { execSync } = require("child_process");

function run(cmd) {
  console.log(`\n$ ${cmd}`);
  execSync(cmd, { stdio: "inherit" });
}

try {
  // 1) Vista previa de lo que va a versionar
  run("npx changeset status");

  // 2) Aplica versiones (puede que no haga nada si no hay changesets)
  run("npx changeset version");

  // 3) ¿Hay cambios en el árbol? (package.json/CHANGELOG.md)
  const status = execSync("git status --porcelain").toString().trim();

  if (!status) {
    console.log("✅ No version changes to commit. Skipping tag/push.");
    process.exit(0);
  }

  // 4) Commit de los bumps
  run("git add -A");
  run('git commit -m "chore: version packages"');

  // 5) Tags por paquete (com.tearingworks.core@X.Y.Z, etc.)
  run("npx changeset tag");

  // 6) Push con tags
  run("git push --follow-tags");

  console.log(
    "\n🚀 Release done."
  );
} catch (err) {
  console.error("\n💥 Release failed.");
  process.exit(1);
}
