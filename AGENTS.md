# Padik MVP

- Use component-oriented development. Follow SOLID and keep each component responsible for one behavior.
- Assign gameplay dependencies explicitly in the Inspector with `[SerializeField]` and cache references used repeatedly.
- Avoid unnecessary singletons and external architecture frameworks. Use C# events for meaningful notifications and ScriptableObjects for configuration when they provide a clear benefit.
- Use the New Input System for gameplay input. Keep input, movement, and camera logic in separate components.
- Keep project-owned assets under `Assets/_Project` and add folders as needed. Preserve imported source assets and existing scene content. Limit changes to the requested task.
- Prefer straightforward code and Inspector-tunable gameplay values.
- Keep the primary working directory at `D:\programs\Padik`. Create project working copies and backups on drive D.
- Use `Assets/Scenes/MVPScene_EnvironmentAdded.unity` as the main working scene. Add new gameplay and objects there. Keep CombatLab closed unless the owner explicitly requests it.
- Do not commit or push changes without the user's approval.

## Verification

- Run the full automated regression suite only at the start or end of a development phase, with the project owner's approval.
- For intermediate tasks, check Unity compilation, inspect the Console for errors, and verify new or changed functionality with focused tests or a short smoke test.
- Skip repeat checks of unchanged systems that the task does not affect.

## Blocking Conditions and Token Efficiency

- If an operation requires manual user interaction, report the blocker and end the current turn.
- Do not continuously poll Unity, MCP, CLI, or external processes while waiting for the user.
- Allow no more than one retry after a failed tool operation.
- Use reasonable timeouts for commands and tests where supported.
- If Unity displays a modal dialog requiring user interaction, stop further Unity operations.
- Do not perform unrelated audits or additional work while blocked.
- Preserve completed work and report the exact action required from the user.
- Resume only the unfinished part after the user confirms that the blocker has been resolved.

## Gameplay configuration

- Store new tunable gameplay balance parameters in the relevant ScriptableObject configuration.
- Add clear English tooltips to configuration fields.
- Update `Documentation/GameplayConfigs.md` when adding or changing a gameplay configuration.
- Keep mutable runtime state outside ScriptableObjects.
- Use a single source of truth for each configuration value.

## Runtime performance

- Gameplay code requires the project owner's explicit approval to use `GetComponent`, `TryGetComponent`, `GetComponents` or their parent/child variants, including `GetComponentInChildren` and `GetComponentInParent`.
- The same approval is required for `FindObjectOfType`, `FindObjectsOfType`, `FindFirstObjectByType`, `FindAnyObjectByType`, `FindObjectsByType`, `GameObject.Find`, `GameObject.FindWithTag`, `GameObject.FindGameObjectsWithTag`, runtime `AddComponent`, `Resources.Load`, and reflection-based dependency resolution. Editor-time scene, component and prefab authoring through Unity CLI or MCP is allowed.
- Prefer event-driven communication where appropriate. Add `Update`, `LateUpdate` or `FixedUpdate` only when the work requires per-frame or physics timing. Unsubscribe from events when the component is disabled or destroyed.
- Cache reusable references and calculated values where appropriate. Keep hot paths free of LINQ, temporary collections, avoidable managed allocations, boxing, string formatting and repeated expensive calculations.
- Avoid unnecessary physics queries. Use allocation-free variants for repeated queries where suitable. Pool frequently created and destroyed gameplay objects when justified, and avoid premature optimization.
- Use ordinary control flow for expected gameplay outcomes. Audit existing code before extending it and verify performance with source inspection and profiling when practical.
- If a restricted or potentially expensive operation is needed, explain its necessity, frequency, expected cost and alternatives. Obtain the project owner's explicit approval before implementing it.
