# GitHub Copilot Instructions for Star Wars - Fully Functional Lightsabers (Continued)

## Mod Overview and Purpose

**Mod Name:** Star Wars - Fully Functional Lightsabers (Continued)  
**Description:** This mod is an update of Jecrell and Xens' original Star Wars mod for RimWorld. It adds constructable full-SFX lightsabers that can activate, load crystals, and deflect bullets. The mod now requires Jecstools for RimWorld 1.7 and has been discontinued, allowing others to remix, recreate, and reuse its assets.

## Key Features and Systems

- **Constructable Lightsabers:** Players can construct lightsabers at the component assembly bench.
- **Crystal Loading:** Crystals can be refined from rocks at the electric smelter and loaded into lightsabers.
- **Deflection and Reflection:** Lightsabers can deflect and reflect bullets, adding a unique combat mechanic.
- **Activatable Effects:** Visual effects and sounds are included when lightsabers are activated.

## Coding Patterns and Conventions

- **Component-Based Design:** The mod uses RimWorld's component system to add functionality to lightsabers, such as activatable effects and crystal slots.
- **Harmony Patching:** The mod uses Harmony patches to modify existing RimWorld behavior, ensuring compatibility and adding new features.
- **XML Integration:** XML files are used to define new game elements such as damage definitions, stats, and thing definitions.

## XML Integration

The mod includes several XML files located in the `Defs` directory. These files define new game elements such as:

- **DamageDefs/PJ_SaberDamage.xml:** Defines damage and hediff related to lightsaber combat.
- **Stats_Weapons_Melee.xml:** Adds stats and damage armor categories for melee weapons.
- **ThingDefs_Items/Items_Unfinished.xml:** Defines unfinished lightsaber components.
- **ThingDefs_Items/PJ_Categories.xml:** Defines new thing categories.
- **ThingDefs_Items/PJ_Items_LSComponents.xml:** Defines lightsaber components.

## Harmony Patching

Harmony patches are used extensively in this mod to:

- Modify the behavior of existing methods to support lightsaber functionality.
- Add new functionality to existing classes without modifying their original code.

## Suggestions for Copilot

- **Component Templates:** Create templates for common components like `CompCrystalSlotLoadable` and `CompLightsaberActivatableEffect` to speed up development.
- **XML Snippets:** Provide snippets for common XML elements used in the mod, such as `DamageDef` and `ThingDef`.
- **Harmony Patch Examples:** Include examples of Harmony patches used in the mod to demonstrate how to modify existing behavior.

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
- Use SonarQubeMCP to query SonarQube issues and quality gates for this project before addressing SonarQube findings.
- Use RimworldMCP to inspect RimWorld logs, exceptions, loaded mods, and game definitions when relevant.
- Use ModIssuesMCP's `get_mod_issues` tool to retrieve this mod's Trello issues when requested. Pass the absolute mod root containing `About\About.xml` as `mod_path`, not the `Source` folder; if unsure, ask the user. Check the freshness metadata; cached issues may not be current.
- MCP tools may require enabling or approval in Visual Studio. Report unavailable tools or errors rather than guessing results.

