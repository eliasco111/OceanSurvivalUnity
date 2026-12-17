# Ocean Survival Project - AGENTS.md

## Project Rules (Unity 2D, C# 9)

### Code Organization
- All numeric constants must live in `Assets/Scripts/Tuning.cs`
- No MonoBehaviour scripts, UI components, or graphics yet
- Use C# 9 language features only

### Testing
- EditMode tests go in `Assets/Tests/EditMode/`
- Use Unity Test Framework / NUnit
- Never edit a test to make it pass

### Constants (defined in Tuning.cs)
- `initialLives = 3`
- `playerMoveSpeed = 5f`
- `enemyMoveSpeed = 3f`
- `shootCooldown = 0.5f`