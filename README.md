# tearingworks

> **Modular Unity framework** — A collection of reusable, battle-tested packages for Unity projects.  
> Built for performance, extensibility and maintainability.

---

## ✨ Overview

**tearingWorks** is a modular ecosystem of Unity packages designed to be dropped into any project.  
It provides a **core foundation** plus specialized modules (AI, FX, etc.) you can install independently.

Key principles:

- ⚡ **Modular** — install only what you need.
- 🧩 **Composable** — modules integrate seamlessly via a shared Core.
- 🎯 **Focused** — each package solves a well-defined problem.
- 🛠️ **Reusable** — written with portability and long-term maintenance in mind.
- 🔒 **Stable GUIDs** — `.meta` files are versioned, ensuring reliable references.

---

## 📦 Packages

| Package                                                     | Description                                                                              |
| ----------------------------------------------------------- | ---------------------------------------------------------------------------------------- |
| [`com.tearingworks.core`](./packages/com.tearingworks.core) | Core utilities, abstractions, messaging, and common runtime/editor extensions.           |
| [`com.tearingworks.ai`](./packages/com.tearingworks.ai)     | AI components and tools built on top of Core. (Controllers, brains, editors, debuggers). |
| (Planned) `com.tearingworks.fx`                             | Visual & audio effects utilities (pooling, feedback systems, helpers).                   |

---

## 🚀 Getting Started

### 1. Install via Git (recommended while pre-release)

Edit your Unity project's `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.tearingworks.core": "git+https://github.com/<your-user>/tearingworks.git?path=packages/com.tearingworks.core#com.tearingworks.core@0.3.0",
    "com.tearingworks.ai": "git+https://github.com/<your-user>/tearingworks.git?path=packages/com.tearingworks.ai#com.tearingworks.ai@0.2.1"
  }
}
```

### 2. (Developers) Prepare Sandbox Unity Project
Generate a currently supported version of unity project, preferably on the same folder this monorepo is.
> refer to `root/packages/com.tearingworks.xxx/package.json` to see current supported Unity version of the desired package

Your schema should look like this:
```console
TearingworksDevEnv
├─Sandbox (Your unity project)
├─tearingworks (This monorepo)
└─Workspace (If you use Vs code)
```

If your having trouble with Omnisharp inside Unity go to: 
```console
Unity -> Edit -> Preferences -> External Tools -> Generate .csproj files for:
```
select Embedded packages, local packages and registry packages

then click "Regenerate project files" and reload your IDE.
