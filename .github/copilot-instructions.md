# GitHub Copilot Instructions for MiningCo. Spaceship (Continued) Mod

## Mod Overview and Purpose
The **MiningCo. Spaceship (Continued)** mod is an update to Rikiki's original mod, enhancing the RimWorld game by introducing advanced spaceships for resource trading, air strikes, and medical assistance. This mod adds several spaceship kinds, including cargo, medical, and dispatcher spaceships, allowing players to expand their colony's capabilities. The mod also includes a feature for requesting air strikes against raiders and sending injured pawns to the orbital station for medical treatment. The mod is compatible with the Vanilla Expanded Framework and can be added to existing saves.

## Key Features and Systems

1. **Spaceships**:
    - **Cargo Spaceship**: Lands periodically to trade bulk goods.
    - **Medical Spaceship**: Dispatches medics to heal pawns for a price.
    - **Dispatcher Spaceships**: Pays to use landing pads for dropping and picking expedition teams.

2. **Air Strike Feature**:
    - Allows players to request air strikes to crush intruders. Warning: MiningCo. cannot be held responsible for collateral damage.

3. **Orbital Medical Station**:
    - Injured pawns can be sent to the orbital station for treatment, returning with a drop-pod once healed.

## Coding Patterns and Conventions

1. **C# Coding Patterns**:
    - **Class Naming**: Classes follow PascalCase naming conventions, e.g., `Building_AirstrikeBeacon`.
    - **Method Naming**: Methods follow camelCase naming conventions, e.g., `InitializeAirstrike`.
    - **Comments**: Methods and classes include descriptive comments explaining their functionality.
    - **XML Deserialization**: Methods like `ExposeData` are used for XML deserialization.

2. **XML Integration**:
    - XML files are used to define various game elements such as spaceship kinds, ammo definitions, and pawn kinds.
    - XML files are located in the `Defs` directory and are structured to match RimWorld's XML schema.

## Harmony Patching

The mod uses Harmony patching to integrate new features with the existing RimWorld codebase. Harmony patches are used to modify or extend the behavior of vanilla methods.

### Example Harmony Patch

csharp
using HarmonyLib;
using RimWorld;
using Verse;

namespace MiningCoSpaceship
{
    [HarmonyPatch(typeof(Pawn), "TakeDamage")]
    public static class Pawn_TakeDamage_Patch
    {
        public static void Postfix(Pawn __instance, DamageInfo dinfo)
        {
            if (__instance.Dead)
            {
                // Custom behavior when a pawn dies
            }
        }
    }
}


## Suggestions for Copilot

1. **XML Definitions**:
    - When creating new XML definitions, ensure they follow the RimWorld XML schema.
    - Use existing XML files as templates for new definitions.

2. **C# Code**:
    - Use descriptive variable and method names.
    - Include comments to explain complex logic.
    - Use Harmony patches to extend or modify vanilla functionality.

3. **Testing**:
    - Test new features in a new world to avoid compatibility issues.
    - Check for null references and handle potential errors gracefully.

4. **Documentation**:
    - Update the mod's README with new features and changes.
    - Provide clear instructions for installation and usage.

By following these guidelines, developers can contribute effectively to the **MiningCo. Spaceship (Continued)** mod and ensure compatibility with the RimWorld game.

---
For more information, please refer to the [Mod's GitHub Repository](https://github.com/YourUsername/MiningCoSpaceship) and the [RimWorld Modding Guide](https://rimworldwiki.com/wiki/Modding).

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

