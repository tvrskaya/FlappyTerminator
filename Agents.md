# Development Rules

## Authority
- The human owns all game design decisions.
- Do not invent gameplay mechanics, restrictions, interactions or balancing rules.
- If a gameplay requirement is ambiguous, ask before implementing it.
- Technical implementation decisions are delegated unless explicitly restricted.

## Implementation
- Inspect existing systems before creating new ones.
- Reuse existing movement, damage, input and visualization systems wherever appropriate.
- Do not modify unrelated systems.
- Do not perform unsolicited refactoring.
- Do not introduce dependencies or architectural abstractions without justification.
- Expose gameplay tuning parameters in the Unity Inspector where practical.

## Workflow
1. Analyze the requested feature and existing implementation.
2. Identify missing gameplay decisions and possible conflicts.
3. Propose a behavioral specification and implementation plan.
4. Wait for approval before modifying code.
5. Implement only the approved scope.
6. Report changed files, assumptions, tests and manual verification steps.

## Priorities
- Controllability over autonomy.
- Playable functionality over architectural sophistication.
- Small, reversible changes over large rewrites.
- Explicit requirements over inferred intentions.
