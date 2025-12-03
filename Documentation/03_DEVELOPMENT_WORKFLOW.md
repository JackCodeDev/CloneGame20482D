# 📋 DEVELOPMENT WORKFLOW - AGILE PRODUCTION

> **AAA Production Documentation | Part 3 of 28**

---

## 🎯 OBJECTIVES

After reading this document, you will:
- ✅ Understand Agile/Scrum workflow for game dev
- ✅ Plan sprints and tasks effectively
- ✅ Use task management tools (Trello/Jira)
- ✅ Track progress and velocity
- ✅ Collaborate efficiently (solo or team)

**⏱️ Reading Time:** 20 minutes  
**Prerequisites:** [02_PRODUCTION_STRUCTURE.md](02_PRODUCTION_STRUCTURE.md)

---

## 🔄 AGILE METHODOLOGY FOR GAMES

### Why Agile for 2048 Ball?

**Traditional Waterfall (❌):**
```
Plan → Design → Code → Test → Deploy
└─ Rigid, no iteration, late feedback
```

**Agile Scrum (✅):**
```
Sprint 1 → Sprint 2 → Sprint 3 → ... → Release
  ↓         ↓         ↓
Plan      Plan      Plan
Code      Code      Code  
Test      Test      Test
Review    Review    Review
```

**Benefits:**
- ⚡ **Fast iteration** - See results every 1-2 weeks
- 🎮 **Playable early** - Test gameplay sooner
- 🔧 **Flexible** - Change direction based on playtesting
- 📊 **Measurable** - Track velocity, predict completion

---

## 📅 SPRINT STRUCTURE

### Sprint Cycle (2 Weeks Recommended)

```
SPRINT CYCLE:
├─ Day 1 (Monday): Sprint Planning
├─ Days 2-9: Development
├─ Day 10: Testing & Bug Fixing
├─ Day 11: Sprint Review & Retrospective
└─ Day 12-14: Weekend / Buffer

Duration: 2 weeks
Velocity: 40-50 story points (solo dev)
```

### Sprint Planning Meeting

**Duration:** 2 hours  
**Attendees:** Team (or solo self-planning)

**Agenda:**
1. **Review previous sprint** (15 min)
   - What worked well?
   - What didn't?
   - Blockers?

2. **Select sprint goal** (15 min)
   - "Implement core gameplay physics"
   - "Create complete UI system"
   - "Polish & optimize for 60 FPS"

3. **Break down tasks** (60 min)
   - User stories → Tasks
   - Estimate story points
   - Assign priorities

4. **Commit to sprint backlog** (30 min)
   - Total points sustainable?
   - Dependencies clear?
   - Definition of Done agreed?

---

## 📝 TASK MANAGEMENT

### Task Board Structure (Trello/Jira)

```
BACKLOG          TODO            IN PROGRESS      TESTING         DONE
│                │               │                │               │
├─ Future        ├─ High Pri     ├─ Ball Physics  ├─ UI System    ├─ Project Setup
├─ Nice to Have  ├─ Medium Pri   ├─ Merge Logic   │               ├─ Git Setup
├─ Ideas         ├─ Low Pri      │                │               ├─ Sprites Created
└─ Research      └─ Bug Fixes    └─ (WIP Limit 2) └─ (Testing)    └─ (Completed)
```

**Columns:**
- **Backlog:** All future work
- **TODO:** Current sprint tasks
- **In Progress:** Active work (WIP limit: 2-3)
- **Testing:** Ready for QA
- **Done:** Completed & verified

### User Story Format

**Template:**
```
As a [user type]
I want [goal]
So that [benefit]
```

**Examples:**
```
Story #1: Ball Dropping
As a player
I want to tap to drop balls
So that I can start playing the game

Tasks:
- [ ] Detect mouse/touch input (3 pts)
- [ ] Spawn ball at tap position (2 pts)
- [ ] Clamp to container width (1 pt)
- [ ] Add drop animation (2 pts)

Total: 8 story points
```

```
Story #2: Merge System
As a player
I want balls to merge on contact
So that I can progress and score points

Tasks:
- [ ] Collision detection (2 pts)
- [ ] Value matching check (1 pt)
- [ ] Merge animation (3 pts)
- [ ] Spawn merged ball (2 pts)
- [ ] Update score (1 pt)
- [ ] Pool old balls (2 pts)

Total: 11 story points
```

### Story Point Estimation

**Fibonacci Scale:** 1, 2, 3, 5, 8, 13, 21

```
1 pt  = Trivial    (15-30 min)   e.g., Change color
2 pts = Easy       (30-60 min)   e.g., Add SFX
3 pts = Medium     (1-2 hours)   e.g., Create UI screen
5 pts = Complex    (2-4 hours)   e.g., Physics tuning
8 pts = Very Hard  (4-6 hours)   e.g., Merge system
13 pts = Epic      (1-2 days)    e.g., Complete UI
21 pts = Too Big   (Break down!) 
```

**Estimation Tips:**
- Compare to previous tasks
- Include testing time
- Add buffer for unknowns
- If > 8 pts, break into subtasks

---

## 🏃 DAILY WORKFLOW

### Solo Developer Schedule

**Morning (9 AM - 12 PM):**
```
09:00 - 09:15  Daily standup (self-check)
              - What did I do yesterday?
              - What will I do today?
              - Any blockers?

09:15 - 12:00  Deep work (coding)
              - Focus on 1-2 tasks
              - Pomodoro: 25 min work, 5 min break
              - No interruptions
```

**Afternoon (1 PM - 5 PM):**
```
13:00 - 15:00  Implementation continues
15:00 - 15:30  Testing & bug fixing
15:30 - 17:00  Documentation / Asset work
17:00 - 17:30  Update task board
              - Move cards
              - Log time
              - Plan tomorrow
```

**Evening (Optional):**
```
19:00 - 21:00  Learning / Research
              - Unity tutorials
              - Game design videos
              - Competitor analysis
```

### Team Workflow

**Daily Standup (15 min):**
- **Time:** Same time every day (e.g., 9:30 AM)
- **Format:** Quick sync, not problem-solving
- **Each person answers:**
  1. What I did yesterday
  2. What I'll do today
  3. Any blockers

**Communication:**
- **Slack/Discord:** Quick questions, updates
- **Git commits:** Multiple times per day
- **Code reviews:** Within 24 hours
- **Pair programming:** Complex features

---

## 📊 PROGRESS TRACKING

### Sprint Burndown Chart

```
Story Points
│
50│ ●               Ideal line
  │  ╲
40│   ●            Actual progress
  │    ╲
30│     ●╲
  │       ╲
20│        ●
  │          ╲
10│           ●
  │             ╲
0 └──────────────●───► Days
  1  2  3  4  5  6  7  8  9 10
```

**Tracking:**
- Update daily
- Compare actual vs ideal
- Adjust if falling behind
- Celebrate if ahead!

### Velocity Measurement

**Sprint 1:**
- Planned: 40 pts
- Completed: 32 pts
- **Velocity: 32 pts/sprint**

**Sprint 2:**
- Planned: 35 pts (based on Sprint 1)
- Completed: 38 pts
- **Velocity: 38 pts/sprint**

**Sprint 3:**
- Planned: 38 pts (average)
- Expected: Improving!

**Use velocity to:**
- Plan future sprints realistically
- Predict project completion
- Identify productivity trends

---

## 🎯 SPRINT MILESTONES (2048 Ball)

### Sprint 1: Foundation (Week 1-2)

**Goal:** Project setup & architecture

**Tasks:**
```
[8 pts] Setup Unity project & Git
[5 pts] Create folder structure
[8 pts] Design system architecture
[5 pts] Write technical design doc
[8 pts] Create ball sprites
[3 pts] Setup audio pipeline

Total: 37 pts
Deliverable: Project ready for coding
```

### Sprint 2: Core Gameplay (Week 3-4)

**Goal:** Playable prototype

**Tasks:**
```
[13 pts] Implement ball physics system
[8 pts]  Create spawning mechanic
[13 pts] Build merge detection & logic
[5 pts]  Add object pooling
[3 pts]  Basic score tracking
[3 pts]  Game over detection

Total: 45 pts
Deliverable: Working prototype
```

### Sprint 3: UI & Systems (Week 5-6)

**Goal:** Feature complete

**Tasks:**
```
[8 pts]  Create UI hierarchy
[5 pts]  Implement main menu
[5 pts]  Create gameplay HUD
[5 pts]  Add game over screen
[8 pts]  AudioManager system
[5 pts]  VFXManager system
[3 pts]  Settings screen

Total: 39 pts
Deliverable: All features present
```

### Sprint 4: Polish (Week 7-8)

**Goal:** Production quality

**Tasks:**
```
[5 pts]  Add particle effects
[3 pts]  Implement screen shake
[3 pts]  Tune audio balance
[5 pts]  Optimize performance (60 FPS)
[8 pts]  QA testing & bug fixes
[5 pts]  Visual polish pass
[3 pts]  Tutorial/onboarding

Total: 32 pts
Deliverable: Polished game
```

### Sprint 5: Release (Week 9-10)

**Goal:** Ship to stores

**Tasks:**
```
[5 pts]  Configure build settings
[8 pts]  iOS build & testing
[8 pts]  Android build & testing
[5 pts]  Create store assets
[3 pts]  Write store descriptions
[5 pts]  Submit to App Store
[5 pts]  Submit to Google Play

Total: 39 pts
Deliverable: Live on stores!
```

---

## 🔧 TOOLS & TEMPLATES

### Recommended Tools

**Task Management:**
- **Trello** - Free, visual, simple
- **Jira** - Advanced, reports, enterprise
- **GitHub Projects** - Integrated with code
- **Notion** - All-in-one workspace

**Time Tracking:**
- **Toggl** - Simple time logging
- **Clockify** - Free, unlimited
- **RescueTime** - Automatic tracking

**Communication:**
- **Slack** - Team chat
- **Discord** - Voice + text
- **GitHub Discussions** - Async

### Trello Board Setup

**Lists:**
1. 📋 Product Backlog
2. 🎯 Sprint Backlog (Current Sprint)
3. 📝 TODO (Today's tasks)
4. 🏃 In Progress (WIP limit: 2)
5. 🧪 Testing
6. ✅ Done

**Labels:**
- 🔴 High Priority
- 🟡 Medium Priority
- 🟢 Low Priority
- 🐛 Bug
- ✨ Feature
- 🎨 Art
- 🔊 Audio
- 📱 Mobile

**Card Template:**
```
Title: [Feature] Ball Merge System

Description:
As a player
I want balls to merge automatically
So that I can score points

Acceptance Criteria:
- [ ] Same-value balls merge on contact
- [ ] Merge animation plays (0.2s)
- [ ] New ball spawns at merge position
- [ ] Score updates correctly
- [ ] Old balls return to pool

Story Points: 8
Priority: High
Sprint: Sprint 2
```

---

## 📚 RELATED DOCUMENTS

**Previous:**
← [02_PRODUCTION_STRUCTURE.md](02_PRODUCTION_STRUCTURE.md)

**Next:**
→ [04_TECHNICAL_REQUIREMENTS.md](04_TECHNICAL_REQUIREMENTS.md)

**Reference:**
→ [25_QUICK_REFERENCE.md](25_QUICK_REFERENCE.md)

---

## ✅ COMPLETION CHECKLIST

- [ ] Understand Agile/Scrum methodology
- [ ] Created task management board (Trello/Jira)
- [ ] Planned first sprint (tasks + estimates)
- [ ] Set up daily workflow schedule
- [ ] Know how to track velocity
- [ ] Reviewed sprint milestones

---

## 🎯 KEY TAKEAWAYS

1. **Sprint = 2 weeks** - Sustainable rhythm
2. **Story points** - Estimate complexity, not time
3. **WIP limits** - Focus on finishing, not starting
4. **Daily updates** - Stay on track
5. **Iterate & improve** - Retrospectives matter

---

**Status:** ✅ Development Workflow Complete  
**Next:** [04_TECHNICAL_REQUIREMENTS.md](04_TECHNICAL_REQUIREMENTS.md)
