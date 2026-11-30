# Enemy AI — ERD

Source: `Assets/Scripts/Combat/EnemyAI.cs`, `EnemyBrains.cs`, `Combat/AI/*`, `Data/Defs.cs`.
Stateless scoring layers (`UtilityScorer`, `InstinctLayer`, `TacticalSynergy`) aren't entities; they read the tables below and emit `ScoredCandidate`s.

```mermaid
erDiagram
    %% ---------- Authored data ----------
    EnemyDef {
        string id PK
        string name
        Tier tier "Normal | Elite | Boss"
        AiKind ai "Basic | Tactical | Boss | Priority"
        AiRole aiRole "Vanguard, Support, Executioner, ..."
        AiTier aiTier "Normal | Enhanced | Elite | Miniboss | Boss"
        InstinctKind instinct "None | Predator | Relentless | Skittish | Territorial | Guardian"
        TargetRule targetRule "Priority AI targeting"
        int turnsPerRound
        float phase2At
        string nextPhase FK "EnemyDef.id"
        string baseEnemyId FK "EnemyDef.id (Enhanced variant)"
        string enhancedVariant FK "EnemyDef.id"
    }

    EnemyAttack {
        string name PK
        string patternId
        int hits
        float power
        Element element
        bool allTargets
        bool self
        bool telegraph
        int mpCost
        int breakPower
        float healAlly
        int summonCount
        int aiPriority
        int cooldown
        int initialCooldown
        float aiMpBelow
        float aiAllyHpBelow
        float aiBreakLeftBelow
    }

    AiProfile {
        AiRole role
        AiTier tier
        InstinctKind instinct
        float instinctWeight
        float memoryDecay
        float recognizeAt
        bool usesPrediction
        bool usesStrategicObjectives
        bool usesSynergySetup
        bool usesConditionList
        bool usesNextTurnResourceAwareness
    }

    IEnemyBrain {
        AiKind kind PK "BasicBrain | TacticalBrain | PriorityBrain | BossBrain"
    }

    %% ---------- Runtime battle ----------
    Battle {
        int round
    }

    Combatant {
        int slot PK
        Side side
        string name
        bool IsSummon
        bool JustReleasedCharge
        bool UsedHeavyThisRound
    }

    EnemyIntent {
        bool charging
        IntentCommitment commitment "Provisional | Committed"
    }

    %% ---------- Encounter coordination ----------
    EncounterBlackboard {
        int CurrentRound
        double LastUpdateMs
        map CommittedDamageByTarget "Combatant -> float"
        map CommittedBreakByTarget "Combatant -> int"
        map PlannedStatusesByTarget "Combatant -> StatusId set"
        set LethalReservations "Combatant"
        map NormalSingleTargetCountByHero "focus cap = 2"
        set HeavyReservedTargets "Combatant"
        set StunReservedTargets "Combatant"
        map ExpectedHealByEnemy "Combatant -> float"
        map PlannedAllyBuffsByEnemy "Combatant -> StatusId set"
    }

    PublishedIntent {
        bool charging
        IntentCommitment commitment
        bool executed
        float expectedDamage
        int expectedBreak
        StatusId_array plannedStatuses
        int planningRound
        int turnIndex
        bool hasHeavy
        bool appliesStun
    }

    %% ---------- Player model / memory ----------
    EncounterTacticalMemory {
        set TriggeredReads "string"
        int ChargeInterruptCount
        double LastMemoryUpdateMs
    }

    HeroBehaviorProfile {
        int offensiveTurns
        int totalDamageDealt
        int healActionsUsed
        int spellCastCount
        int counterStanceCount
        int lastHealRound
        int lastGuardedRound
        map attackCountsByEnemy "Combatant -> int"
        map elementUseCounts "Element -> int"
    }

    BehaviorObservation {
        int round
        BehaviorCategory category "Aggressive, Defensive, BurstDamage, ElementalSpecialist, SupportDependent, FocusFire, BreakSpecialist"
        float weight
        bool isContradiction
    }

    SeenEffectiveness {
        Combatant target PK
        Element element PK
        Effectiveness effect
    }

    IneffectiveStreak {
        Combatant enemy PK
        string moveName PK
        int targetSlot PK
        int count
    }

    %% ---------- Scoring (transient, per decision) ----------
    AiPlanContext {
        list foes "Combatant"
        bool heavyTaken
        int livingSummons
        float hurtAllyFrac
    }

    ScoredCandidate {
        int dataIndex
        bool charging
        float expectedDamage
        float baseScore
        float immediate
        float future
        float role
        float instinct
        float synergy
        float objective
        float adaptation
        float resource
        float repetition
        float risk
        float clampedModifier
        float totalScore
        string readKey
    }

    %% ---------- Trace / replay ----------
    AiTraceLog {
        bool Enabled
    }

    AiDecisionTrace {
        int round
        int turnIndex
        string enemyId FK
        int enemySlot
        string chosenMove
        int chosenTargetSlot
        IntentCommitment commitment
        bool isReevaluation
        bool reevalChangedDecision
        bool usedFallback
        bool adaptationChangedDecision
        string reason
        double decisionMs
    }

    AiCandidateTrace {
        string moveName
        int targetSlot
        bool legal
        string rejectReason
        float totalScore
    }

    BattleRecord {
        int battleSeed PK
    }

    UnitSnapshot {
        string id
        int level
        int hp
        int mp
    }

    RecordedStep {
        bool isPlayer
        int actorSlot
        ActionKind kind
        string skillId
        int targetSlot
    }

    %% ---------- Relationships ----------
    EnemyDef ||--|{ EnemyAttack : "attacks[]"
    EnemyDef ||--|| AiProfile : "AiProfile.For(def)"
    EnemyDef }o--|| IEnemyBrain : "ai selects"
    EnemyDef |o--o| EnemyDef : "nextPhase / enhancedVariant"

    Battle ||--|{ Combatant : "party + enemies"
    Battle ||--|| EncounterBlackboard : "Blackboard"
    Battle ||--|| AiTraceLog : "AiTrace"
    Combatant }o--o| EnemyDef : "enemy (null for heroes)"
    Combatant ||--o| EnemyIntent : "Intent / Charge"
    EnemyIntent }o--|| EnemyAttack : "move"
    EnemyIntent }o--o| Combatant : "target"

    EncounterBlackboard ||--|| EncounterTacticalMemory : "Memory"
    EncounterBlackboard ||--o{ PublishedIntent : "PlannedActions"
    EncounterBlackboard }o--o{ Combatant : "reservations by target"
    PublishedIntent }o--|| Combatant : "enemy"
    PublishedIntent }o--o| Combatant : "target"
    PublishedIntent }o--|| EnemyAttack : "move"

    EncounterTacticalMemory ||--o{ HeroBehaviorProfile : "Profiles[hero]"
    EncounterTacticalMemory ||--o{ SeenEffectiveness : "seenEffectiveness"
    EncounterTacticalMemory ||--o{ IneffectiveStreak : "ineffectiveStreaks"
    HeroBehaviorProfile }o--|| Combatant : "hero"
    HeroBehaviorProfile ||--o{ BehaviorObservation : "observations"

    IEnemyBrain ||--o{ ScoredCandidate : "Decide() via UtilityScorer"
    ScoredCandidate }o--|| AiPlanContext : "scored in"
    ScoredCandidate }o--|| EnemyAttack : "move"
    ScoredCandidate }o--o| Combatant : "target"
    ScoredCandidate }o--|| AiProfile : "weights from"

    AiTraceLog ||--o{ AiDecisionTrace : "Entries"
    AiDecisionTrace ||--o{ AiCandidateTrace : "candidates"
    BattleRecord ||--|{ UnitSnapshot : "party"
    BattleRecord ||--o{ RecordedStep : "steps"
```
