**LAPORAN FINAL PROJECT**

**GENERATIVE AI-ASSISTED GAME DEVELOPMENT**

Workshop Kecerdasan Buatan Generatif untuk Game

**FELNA**

[Nama]

[NRP] / 3 D4 GT A

2026/2027

# IDENTITAS PROJECT

| **Informasi** | **Isi** |
| --- | --- |
| Judul Game | Felna |
| Nama / Tim | [Nama] |
| NRP / Kelas | [NRP] / 3 D4 GT A |
| Genre | Party-based turn-based roguelike RPG (dark fantasy) |
| Format | 2D pixel art, kamera combat side-view, resolusi referensi 640×360 |
| Game Engine | Unity 6 (6000.3.16f1), URP 2D + Pixel Perfect Camera, C# |
| Target Platform | PC (Windows), keyboard, mouse, dan gamepad |
| AI Tools | Claude Code, Claude Design, Antigravity, Figma MCP |

# BAB I — GAME CONCEPT

**1.1 Deskripsi Game**

| Felna adalah RPG roguelike berbasis giliran dengan latar dark fantasy. Dunia Felna hampir hancur oleh daemon, dan Kerajaan Emerose menjadi tempat aman terakhir. Di kota Geistwald, sebuah portal ke *The World's Between* muncul setiap bulan purnama. Wilayah itu terdiri dari delapan layer yang masing-masing dikuasai seorang boss. Pemain membentuk party empat petualang, bersiap di hub Geistwald City, lalu menembus layer demi layer lewat node map bercabang. Combat memakai antrean inisiatif berbasis Speed dan QTE (timed input) pada setiap serangan dan pertahanan. Kekalahan seluruh party mengakhiri progres dungeon yang sedang berjalan. |
| --- |

**1.2 Target Player**

| Target utama adalah pemain PC usia remaja hingga dewasa (13+) yang menyukai JRPG taktis dan roguelike, seperti penggemar genre party-based turn-based RPG dengan nuansa anime. Feel yang dituju adalah *Relentless Tactical Survival*: game terasa kejam tetapi tidak sewenang-wenang. Setiap kekalahan harus bisa dijelaskan oleh keputusan pemain, bukan oleh keberuntungan. Pemain harus merasakan tegangnya mengelola sumber daya yang terbatas, kepuasan saat membangun party yang saling melengkapi, dan sensasi aktif dari QTE di tengah combat berbasis giliran. |
| --- |

**1.3 Core Gameplay**

| 1. **Membentuk party.** Pemain membuat 4 karakter dari 7 race, 8 class, dan 10 background, dengan Point Buy 27 poin untuk 6 Ability Score. 2. **Menjelajah dungeon.** Pemain memilih jalur pada node map (Battle, Elite, Event, Treasure, Rest, Shop, Boss). 3. **Bertarung.** Combat berbasis giliran dengan urutan dari Effective SPD tanpa RNG. Pemain memilih aksi dan target, lalu menjalankan QTE ofensif (timing, charge, moving target, combo) dan QTE defensif (block, dodge arah, ward rune) yang memengaruhi damage dan Break. 4. **Mengembangkan karakter.** EXP, level (cap 15), skill rank, talent, equipment 8 slot, relic, dan dungeon modifier. 5. **Mengelola ekonomi.** Gold dipakai di Dungeon Shop dan enam fasilitas Hub (Shop, Armory, Blacksmith, Training Ground, Temple, Magic Shop). |
| --- |

**1.4 Core Loop**

| **[ TEMPAT GAMBAR / SCREENSHOT ]***Gambar 1. Core Loop Game* |
| :---: |

> Diagram di bawah bisa di-render (misalnya di mermaid.live) lalu disimpan sebagai Gambar 1.

```mermaid
flowchart LR
    A[New Game] --> B[Character Creation<br/>4 hero]
    B --> C[Tutorial Prologue<br/>3 node]
    C --> D[Hub Geistwald City<br/>persiapan, belanja, save]
    D --> E[Dungeon Map<br/>pilih node]
    E --> F{Node}
    F -->|Battle / Elite / Boss| G[Combat + QTE]
    F -->|Event / Treasure / Rest / Shop| H[Keputusan & sumber daya]
    G --> I[Reward<br/>EXP, Gold, item, modifier]
    H --> E
    I --> E
    E -->|Boss dikalahkan| J[Dungeon Clear<br/>progres di-commit]
    J --> D
    G -->|Party wipe| K[Main Menu<br/>progres dungeon hilang]
```

| Pemain menyiapkan party di Hub, lalu masuk dungeon dan memilih node satu per satu. Setiap battle memberi reward (EXP, Gold, item, atau modifier) yang memperkuat party untuk node berikutnya. Setelah boss layer dikalahkan, progres dungeon di-commit (EXP, level, equipment, dan Run Gold dikonversi 1:1 menjadi Hub Gold), lalu pemain kembali ke Hub untuk bersiap menghadapi layer berikutnya. Jika party wipe, progres dungeon yang belum di-commit hilang dan pemain kembali ke Main Menu. Progres yang sudah di-commit, Hub Gold, dan relic tetap tersimpan. |
| --- |

**1.5 Character & Environment**

| **Komponen** | **Deskripsi** |
| --- | --- |
| Character | Party 4 hero yang dibentuk pemain: 7 race (Human, Elf, Dwarf, Halfling, Dragonborn, Liichtian, Merfolk) dan 8 class (Fighter, Barbarian, Rogue, Ranger, Cleric, Wizard, Warlock, Druid). Setiap class punya skill tier 1–5 dan talent pool sendiri. Musuh Dungeon 1 bertema undead kerajaan runtuh (Hollow Squire, Gravebound Archer, Soul Reaper, Royal Ossuary Knight, dan lainnya), dengan boss Zoroa *The Harvester of Soul* (2 fase, dua giliran per round). |
| Environment | Hub Geistwald City (kota terakhir Emerose) dan delapan layer *The World's Between*. Layer 1 (*Ashen Ruins*) adalah kerajaan kuno yang runtuh. Layer berikutnya meliputi The Forgotten Prison, Colosseum, dunia yang hancur oleh sihir, The Golden Land, tanah tercemar, pegunungan naga, dan Endworld. |
| Gameplay Object | Node map (Battle, Elite, Event, Treasure, Rest, Shop, Boss), 89 equipment (72 standar + 17 cursed), 31 relic, dungeon modifier, consumable (Draught, Ether, Elixir), dan panel QTE. |

| **[ TEMPAT GAMBAR / SCREENSHOT ]***Gambar 2. Character / Environment* |
| :---: |

> Saran gambar: gabungan `ArtPreview/combat_fighter.gif`, `ArtPreview/combat_enemy_zoroa_p1.gif`, dan screenshot Hub/Map.

# BAB II — PEMANFAATAN GENERATIVE AI

**2.1 AI yang Digunakan**

| **Tahap** | **Tool / Model** | **Kegunaan** |
| --- | --- | --- |
| Game Design | Claude Code, Antigravity | Menyusun dan mengonsolidasi GDD (v1.6, berbahasa Indonesia), spesifikasi sistem (Enemy AI, QTE Variation, Analysis System, Attribute Progression, D20 Attribute Check), simulasi balancing (`BalanceSimulation`), dan dokumen handoff antar-sesi. |
| Visual / 2D / 3D | Claude Code (skill pixel art *codixel*), Claude Design, Figma MCP | Membuat sprite hero, musuh, ikon, dan FX secara prosedural lewat script generator JavaScript (`Tools/PixelArt`, `Tools/Fx`). Merancang sistem UI dan 25+ layar di Claude Design dan Figma. Mengekspor desain Figma ke UXML/USS untuk Unity. |
| Programming | Claude Code, Antigravity | Menulis sekitar 109 script C# (combat, QTE, data, run, screens, UI, audio) serta editor tool (`FigmaCatalogBuilder`). |
| Audio | Claude Code (sintesis prosedural), [isi tool musik, contoh: Suno / Udio / komposisi sendiri] | SFX UI dan combat disintesis lewat kode (`Sfx.cs`, misalnya hover chime 0,25 detik dengan partial E6–E8). Musik: 12 track (Main Menu, Map, Hub, Battle 1–3, Zoroa fase 1–2, dan lainnya). |
| Debugging / Testing | Claude Code, Antigravity | Menulis 39 file test (EditMode dan PlayMode), menjalankan test via `Tools/Run All Tests`, menganalisis log, dan memperbaiki bug (UI overflow, boss timeout, keseimbangan audio). |

**2.2 Contoh Prompt dan Output**

> Prompt di bawah adalah ringkasan dari sesi kerja nyata. Ganti dengan kutipan prompt asli jika tersedia.

| **No** | **Kebutuhan** | **Prompt** | **Keputusan** |
| --- | --- | --- | --- |
| 1 | Sprite musuh Dungeon 1 dan animasi combat | "Remodel sprite musuh Dungeon 1 dan buat animasi idle dan attack dalam gaya modern pixel art dark fantasy, ukuran sesuai combat box 88×108." | Direvisi. Ukuran dan palet disesuaikan beberapa kali sampai konsisten dengan hero. |
| 2 | Halaman Analysis dengan ikon status di Figma | "Buat halaman Analysis (Enemies, Allies, Status Effect Glossary) di file Figma FELNA memakai komponen dan ikon game asli." | Dipakai. Ikon di-upscale 4× nearest-neighbour agar tetap tajam, lalu diekspor ke Unity. |
| 3 | Enemy AI | "Implementasikan Enemy AI System Spec v1.1 Stage 0–3: PriorityBrain, UtilityScorer, EncounterBlackboard, dan PlayerModel, beserta test-nya." | Dipakai. Tetap diuji ulang lewat simulasi balancing. |
| 4 | SFX UI | "Buat SFX hover UI 0,25 detik yang lembut dan elegan untuk JRPG anime dark fantasy." | Direvisi. Loudness diseimbangkan dan frekuensi yang menusuk dihilangkan (commit `e864c5d`). |
| 5 | Mekanik Zoroa | "Boss Zoroa mendapat dua giliran per round dan skill Harvest Call untuk memanggil minion." | Dipakai dengan tuning. ATK Zoroa ×0,80 dan HP boss ×1,30 setelah playtest. |

| **[ TEMPAT GAMBAR / SCREENSHOT ]***Gambar 3. Contoh hasil Generative AI* |
| :---: |

> Saran gambar: `ArtPreview/combat_anims.png`, `Tools/PixelArt/preview/support_enemies.png`, dan screenshot frame Analysis di Figma.

**2.3 Human-in-the-Loop**

| AI dipakai sebagai alat produksi. Arah dan keputusan tetap di tangan saya. **(1) Visi dan desain:** konsep dunia Felna, lore delapan layer dan boss-nya, pilar *Relentless Tactical Survival*, serta keputusan desain seperti relic tidak terbawa ke New Game, party tepat 4 orang, dan level cap 15 ditetapkan oleh saya. AI membantu menuliskan dan merapikannya ke GDD. **(2) Kurasi visual:** setiap sprite dan ikon hasil generator ditinjau lewat preview GIF/PNG, lalu diminta revisi bila bentuk, palet, atau ukurannya tidak sesuai art direction. **(3) Balancing:** angka EXP, Gold, HP boss, dan pacing level (target level 13 setelah Dungeon 1) diputuskan dari hasil simulasi dan playtest saya sendiri. **(4) Verifikasi:** setiap perubahan kode dijalankan di Unity Editor dan diuji lewat test suite. Bug yang ditemukan saat playtest (UI overflow, cursor overlap, boss timeout) dilaporkan balik ke agent. **(5) Kontrol versi:** sesuai aturan `AGENTS.md`, agent dilarang commit atau push otomatis. Semua perubahan saya review dan commit sendiri. |
| --- |

# BAB III — AI AGENT & TECHNICAL ARCHITECTURE

**3.1 Arsitektur**

| **[ TEMPAT GAMBAR / SCREENSHOT ]***Gambar 4. AI Model → AI Agent → MCP/Tools → Project → Game Engine* |
| :---: |

```mermaid
flowchart LR
    M[AI Model<br/>Claude Opus / Sonnet<br/>Gemini via Antigravity] --> AG[AI Agent<br/>Claude Code, Antigravity]
    AG --> T1[Tools lokal<br/>baca/tulis file, shell, git status]
    AG --> T2[Figma MCP<br/>baca & tulis file desain]
    AG --> T3[Skill codixel<br/>generator pixel art Node.js]
    CD[Claude Design] --> FG[Figma<br/>Design System + 25 layar]
    T2 --> FG
    FG -->|export UXML/USS| P
    T1 --> P[Project Unity<br/>Assets/Scripts, Docs, Resources, Tests]
    T3 -->|PNG/GIF sprite| P
    P --> U[Unity Editor<br/>compile, Play Mode, Test Runner]
    U -->|TestResults, log, playtest| AG
```

| Model AI (Claude, dan Gemini/Claude di Antigravity) adalah "otak" yang memahami instruksi. Model dijalankan oleh agent (Claude Code di desktop app dan Antigravity sebagai IDE agentic) yang bisa bertindak langsung di komputer. Agent mengakses project lewat tools: membaca/menulis file, menjalankan perintah shell, dan menjalankan generator pixel art. Agent mengakses desain lewat Figma MCP. Claude Design dipakai untuk eksplorasi arah UI, lalu hasilnya dibangun menjadi design system di Figma. Semua output (script C#, dokumen GDD, sprite, UXML/USS) masuk ke folder project Unity. Unity mengompilasi dan menjalankan game serta test. Hasil test (`TestResults.txt`) dan laporan playtest saya menjadi umpan balik untuk iterasi berikutnya. |
| --- |

**3.2 AI Agent**

| **Komponen** | **Penjelasan** |
| --- | --- |
| Agent / Tool | Claude Code (Anthropic, Code tab di Claude desktop app) dan Antigravity (Google, agentic IDE). |
| Model | Claude Opus / Sonnet (Claude Code); [isi model yang dipakai di Antigravity, contoh: Gemini 3 Pro / Claude Sonnet]. |
| Fungsi Agent | Menulis dan me-refactor kode C#, menyusun GDD dan spesifikasi sistem, membuat sprite lewat generator, menulis dan menjalankan test, men-debug, menulis dokumen handoff (`handoff.md`, `Assets/Docs/*_Handoff.md`) agar konteks tidak hilang antar-sesi, dan membaca/menulis file Figma lewat MCP. |
| Input | Prompt bahasa natural (Indonesia/Inggris), GDD dan spesifikasi, file kode yang ada, aturan `AGENTS.md`, screenshot atau laporan bug dari playtest, hasil test, dan URL/file key Figma. |
| Output | Script C# dan test, dokumen Markdown (GDD, spec, handoff), script generator dan aset PNG/GIF, frame dan komponen Figma, file UXML/USS, serta ringkasan perubahan (tanpa commit otomatis). |

**3.3 MCP**

| Project menggunakan **Figma MCP** (server resmi Figma). Fungsinya: **(1)** membaca struktur file desain FELNA (halaman Foundations, Components, Screens) melalui `get_metadata`, `get_design_context`, dan `get_screenshot`; **(2)** menulis langsung ke Figma melalui `use_figma`, misalnya membuat variable collection yang mencerminkan `Palette.cs`, text style, komponen (Button, Gauge, Hero Card, Turn Chip, Element Chip, Analysis/Status Card), serta layar baru (22d Analysis · Enemies, 22e Analysis · Allies, 22f Status Effect Glossary); **(3)** mengunggah ikon game asli sebagai komponen `Icon/Element`, `Icon/Status`, dan `Icon/Racial`. Hasil desain diekspor ke `Assets/Figma/FELNA---UI-UX-Design/` sebagai UXML/USS dan dirangkai di Unity oleh `FigmaCatalogBuilder.cs` dan `FigmaUi.cs`. Di luar MCP, agent berinteraksi dengan project Unity lewat tools file system dan shell bawaan agent. |
| --- |

**3.4 Hubungan dengan Game Engine**

| Agent tidak mengoperasikan Unity Editor secara langsung. Agent membuat atau mengubah file di folder `Assets/` (script C#, ScriptableObject `MusicLibrary.asset`, sprite di `Resources/`, UXML/USS). Saat Unity Editor kembali fokus, Unity mengimpor ulang dan mengompilasi file tersebut. Alur kerjanya: **(1)** agent menulis kode dan test; **(2)** saya membuka Unity, memastikan tidak ada compile error, lalu menjalankan `Tools/Run All Tests` (menggunakan `TestRunnerApi`) yang menulis hasilnya ke `TestResults.txt`; **(3)** agent membaca hasil test dan memperbaiki yang gagal; **(4)** saya memainkan game di Play Mode untuk mengecek feel, UI, dan audio; **(5)** temuan playtest dikembalikan ke agent sebagai prompt berikutnya. |
| --- |

# BAB IV — IMPLEMENTASI GAME

**4.1 Implementasi Gameplay**

| **Character Creation:** Point Buy 27 poin (skor 8–15 sebelum bonus race), race dengan racial feat, class dengan skill tier, dan background dengan 5 rank. **Map:** `MapGenerator` membuat node map bercabang per stage. Dungeon 1 punya 3 stage dengan miniboss Soul Reaper dan Royal Ossuary Knight, lalu final boss Zoroa. **Combat:** `Battle` dan `Combatant` mengatur Dynamic Initiative Queue berbasis Effective SPD (modifier dibatasi 0,50–1,50), damage Physical/Elemental/Almighty dengan pembulatan floor sekali per hit, critical, affinity musuh (weak/resist/null/drain/reflect), status effect (Control Effect tidak menumpuk dan memberi imunitas 1 giliran), dan Break/Poise gauge. **QTE:** `QteFactory` memilih jenis QTE dari data skill: timing, `ChargeQte` (tahan-lepas untuk skill power ≥ 1,8), `MovingTargetQte` (ranged), `ComboQte` (AoE/multi-hit), `WardQte` (rune vs. sihir musuh), serta dodge arah dengan feint. Grade Perfect/Good/Poor memberi damage 1,2×/1,0×/0,75×. **Enemy AI:** `PriorityBrain` + `UtilityScorer` + `EncounterBlackboard` + `PlayerModel`, ditambah Enhanced Common Variants dan On-Defeat Transformation. **Progresi:** EXP Normal 150 / Elite 350 / Boss 750, kurva `100 + 25×(level−1)`, talent di level 3/6/9/12/15. **Persistensi:** 5 slot save (1 auto + 4 manual), save hanya di Hub, dan commit boundary saat dungeon clear. |
| --- |

| **[ TEMPAT GAMBAR / SCREENSHOT ]***Gambar 5. Gameplay* |
| :---: |

> Saran gambar: screenshot combat yang memperlihatkan turn queue, panel QTE, dan HUD party.

**4.2 Implementasi Asset**

| **Asset** | **Format** | **Sumber / AI** | **Keterangan** |
| --- | --- | --- | --- |
| Character | 2D | Claude Code + skill codixel (generator `Tools/PixelArt/heroes.js`, `anims.js`) | Sprite hero 22×27 px (di-scale 4× ke combat box 88×108) dengan frame idle, act, hit, dan KO; ramp warna hue-shift dan pencahayaan per bagian. |
| Environment | 2D | Claude Code (`prologue.js`, `extra_art.js`), Claude Design, Figma | Latar dan elemen UI Hub, Map, dan Prologue; palet "Starlit Reliquary" (`Palette.cs`). |
| Prop | 2D | Claude Code (`icons.js`, `iconsets.js`, `Tools/Fx/*.js`) | Ikon equipment, elemen, status, racial ability, talent, serta FX (impact frame, status mark, death). Musuh: `enemies.js` dan `zoroa.js` (frame idle dan attack). |
| Audio | OGG (musik), WAV/prosedural (SFX) | Musik: [isi tool musik]; SFX: disintesis oleh kode `Sfx.cs` buatan Claude Code, dengan opsi override dari `Resources/Sfx` | 12 track musik (`Assets/Music`) dan 44 file SFX; `MusicManager` mengatur crossfade per state game. |

**4.3 Implementasi Game Engine**

| **Scene & routing:** game memakai satu scene dengan state machine di `Core/Game.cs`. Enum `GameState` (MainMenu, CharacterCreation, Hub, Map, Combat, Reward, Event, Shop, Rest, Talents, Save/Load, DungeonClear, dan lainnya) memetakan setiap state ke satu class layar di `Scripts/Screens/`. **Struktur script:** `Combat/` (Battle, Combatant, EnemyAI, Damage, Status), `Qte/`, `Data/` (Database, katalog equipment/relic/modifier, CharacterCreation, SaveSystem, Dungeon1Roster), `Run/` (RunState, MapGenerator, Rewards, RelicManager), `Render/` (PixelFont, Palette, UnitArt), `Ui/` (FigmaUi, UitkMenu), dan `Audio/`. **Input:** `Controls.cs` menyatukan keyboard, mouse, dan gamepad. **Integrasi asset:** sprite dimuat dari `Resources/Heroes`, `Resources/Enemies`, `Resources/Icons`, dan `Resources/Fx`; musik dari `MusicLibrary.asset`; layar UI dari UXML/USS hasil ekspor Figma (UI Toolkit). Kamera memakai URP 2D Pixel Perfect Camera pada 640×360. |
| --- |

# BAB V — TESTING & EVALUATION

**5.1 Functional Testing**

> Hasil otomatis terakhir (`TestResults.txt`): **689 passed, 0 failed, 4 skipped**.

| **Fitur** | **Pengujian** | **Hasil** | **Status** |
| --- | --- | --- | --- |
| Movement | Navigasi menu dan node map dengan keyboard, mouse, dan gamepad (`UiButtonPlayTests`, playtest manual) | Kursor dan seleksi berpindah dengan benar; bug cursor overlap di Character Creation sudah diperbaiki | Pass |
| Interaction | Pemilihan aksi/target, QTE ofensif dan defensif, serta interaksi Shop, Hub, dan Event (`QteTests`, `BattleTests`, `InventoryAndEquipment`) | Grade QTE memengaruhi damage dan Break sesuai spesifikasi; pembelian di atas batas stack ditolak tanpa memotong gold | Pass |
| Gameplay | Alur Prologue → Hub → Dungeon 1 → Zoroa (`GameFlowTests`), Enemy AI, affinity, status, dan simulasi pacing 200 map (`BalanceSimulation`) | Median level 13–14 setelah Dungeon 1 sesuai target; boss timeout di simulasi sudah diperbaiki | Pass |
| Audio | Musik berganti per state dan SFX diputar (`MusicPlayModeTests`, cek dengar manual) | Musik crossfade dengan benar; loudness sudah diseimbangkan | Pass |
| Completion | Dungeon clear meng-commit progres; party wipe membuang progres dungeon; save/load (`RunStateTests`, `SaveSystem`) | Commit boundary dan rollback EXP/SP/skill rank berjalan benar | Pass (Dungeon 1). Dungeon 2–8 dan ending belum memiliki konten. |

**5.2 Evaluasi Generative AI**

| **Output AI** | **Masalah / Kelebihan** | **Tindakan** |
| --- | --- | --- |
| Sistem combat, QTE, dan Enemy AI (C#) | Kelebihan: cepat, terstruktur, dan langsung disertai unit test. Masalah: beberapa nilai awal tidak seimbang (boss terlalu kuat, EXP terlalu kecil). | Dipakai, angka direvisi lewat simulasi dan playtest |
| Sprite hero dan musuh (generator codixel) | Kelebihan: konsisten, bisa diregenerasi, dan berukuran pixel-perfect. Masalah: versi awal kurang ekspresif sehingga perlu remodel. | Direvisi |
| SFX sintesis prosedural | Kelebihan: ringan dan tanpa masalah lisensi. Masalah: versi awal terdengar tajam dan terlalu keras. | Direvisi (commit `e864c5d`) |
| Layout UI Character Creation | Masalah: teks overflow, clipping, dan cursor overlap. | Direvisi (commit `3a122dc`, `681e22e`) |
| Lineage Dragonborn versi lain (v1.1) | Masalah: AI membuat dua versi dokumen race yang saling bertentangan. | Ditolak. Satu versi dipilih (Crimson/Stone/Azure/Frost) dan konflik dicatat di GDD Bab 21. |
| Dokumen handoff antar-sesi | Kelebihan: konteks proyek tidak hilang antar-sesi dan antar-agent. | Dipakai |

**5.3 Keterbatasan AI**

| **(1) Konteks terbatas:** di project besar (GDD lebih dari 9.000 baris dan 109 script), agent bisa lupa keputusan lama. Solusinya adalah `handoff.md`, dokumen handoff per fitur, dan memori project. **(2) Inkonsistensi:** AI pernah menghasilkan data yang bertentangan, misalnya nama dungeon berbeda di `MapGenerator.cs`, `SaveSystem.cs`, dan GDD, serta jumlah class 8 vs. 9 di dokumen lama. Semua ini harus dicek manual. **(3) Tidak bisa merasakan game:** AI tidak bisa menilai feel QTE, timing animasi, atau enak-tidaknya musik. Semua itu butuh playtest manusia. **(4) Balancing:** angka buatan AI masih berupa tebakan awal dan baru valid setelah diuji lewat simulasi dan playtest. **(5) Visual:** AI kesulitan menilai kualitas estetika pixel art sendiri, sehingga revisi berulang tetap dibutuhkan. **(6) Interaksi engine:** agent tidak mengoperasikan Unity Editor secara langsung. Compile, Play Mode, dan pengecekan visual tetap saya lakukan sendiri. **(7) Risiko keamanan repo:** agent bisa ikut men-stage file internal (`.claude/`, log). Karena itu aturan `AGENTS.md` dan `.gitignore` dibuat. |
| --- |

# BAB VI — HKI, LISENSI & AI DISCLOSURE

**6.1 Asset & License**

| **Asset** | **Sumber / Tool** | **License / Status** |
| --- | --- | --- |
| Character | Dibuat prosedural oleh script generator yang ditulis Claude Code (skill codixel), dengan arahan dan kurasi saya | Karya orisinal project. Output AI digunakan sesuai Ketentuan Layanan Anthropic. |
| Environment | Claude Code, Claude Design, Figma (desain saya) | Karya orisinal project |
| 3D Asset | Tidak ada; game sepenuhnya 2D | — |
| Audio | SFX: sintesis kode (`Sfx.cs`). Musik: [isi tool/sumber] | SFX: orisinal. Musik: [isi lisensi, contoh: lisensi komersial sesuai paket Suno, atau "untuk keperluan akademik/non-komersial"] |
| Font | DotGothic16, Silkscreen, Pixelify Sans (Google Fonts) | SIL Open Font License 1.1 |

**6.2 AI Disclosure**

| **Desain game dan cerita:** konsep, lore Felna, delapan layer dan boss-nya, serta pilar desain berasal dari saya. AI (Claude Code, Antigravity) membantu menyusun, mengembangkan detail sistem, dan mengonsolidasi semuanya menjadi GDD v1.6 dan dokumen spesifikasi. Keputusan akhir ada pada saya. **Kode:** sebagian besar kode C# dan test ditulis oleh AI agent berdasarkan spesifikasi dan instruksi saya. Saya mereview, menguji di Unity, melaporkan bug, dan melakukan semua commit sendiri. **Visual:** sprite, ikon, dan FX dihasilkan oleh script generator yang ditulis AI. Saya menentukan art direction, meninjau setiap preview, dan meminta revisi. Desain UI dieksplorasi dengan Claude Design, lalu dibangun di Figma dengan bantuan Figma MCP. Saya menentukan layout, alur layar, dan menyetujui hasil akhirnya. **Audio:** SFX disintesis oleh kode buatan AI, lalu loudness dan karakter suaranya saya tuning lewat revisi. Musik: [jelaskan sumber dan kontribusimu, contoh: dibuat dengan Suno dari prompt dan judul yang saya tulis, lalu dipilih dan diedit]. **Balancing dan testing:** target pacing, angka akhir, dan penilaian feel ditentukan dari playtest saya. |
| --- |

# BAB VII — KESIMPULAN

**7.1 Kesimpulan**

| Project berhasil menghasilkan vertical slice Felna yang bisa dimainkan dari awal sampai akhir Dungeon 1: character creation 4 hero (7 race, 8 class, 10 background), Tutorial Prologue, Hub dengan enam fasilitas, Dungeon 1 tiga stage dengan miniboss, elite, dan boss Zoroa dua fase, combat turn-based dengan berbagai jenis QTE, Enemy AI utility-based, sistem equipment (89 item), relic (31), modifier, save/load 5 slot, serta UI hasil pipeline Figma → Unity. Kualitas kode dijaga oleh 689 test otomatis yang lulus. Ini menunjukkan alur kerja AI-assisted dapat menghasilkan sistem RPG yang kompleks dalam waktu sekitar satu bulan (akhir Oktober–akhir November 2026). |
| --- |

**7.2 Evaluasi Penggunaan GenAI**

| **Paling membantu:** pemrograman sistem yang besar dan saling terkait (combat, data, save) beserta unit test-nya; penyusunan dan sinkronisasi GDD; serta pembuatan aset pixel art yang konsisten lewat generator yang bisa diregenerasi. Figma MCP juga mempercepat pembuatan design system dan layar UI. **Paling butuh intervensi manusia:** balancing dan game feel (timing QTE, kesulitan boss, pacing EXP), estetika visual dan audio, menjaga konsistensi keputusan desain antar-sesi, serta verifikasi di Unity Editor. Peran saya bergeser dari menulis setiap baris kode menjadi director dan reviewer yang menetapkan arah, menguji, dan memutuskan. |
| --- |

**7.3 Pengembangan Selanjutnya**

| 1. Membangun konten Dungeon 2 (*The Forgotten Prison*, boss Lilia) sebagai template untuk Dungeon 3–8. 2. Menyatukan nama resmi layer di semua file. 3. Menambahkan pemilih lineage Dragonborn dan menyimpan lineage per karakter. 4. Membuat final boss Helelios, ending, dan run summary. 5. Menambah event pool dan musuh unik untuk setiap layer. 6. Melakukan playtest dengan pemain luar untuk menyeimbangkan difficulty. 7. Membuat build rilis PC dan halaman itch.io. |
| --- |

# DAFTAR PUSTAKA / REFERENSI

| 1. Unity Technologies. *Unity Manual (Unity 6)*: UI Toolkit, Universal Render Pipeline 2D, 2D Pixel Perfect, Test Framework. https://docs.unity3d.com/ 2. Anthropic. *Claude Code Documentation*. https://docs.claude.com/en/docs/claude-code 3. Anthropic. *Model Context Protocol*. https://modelcontextprotocol.io/ 4. Figma. *Figma MCP Server Guide*. https://help.figma.com/ 5. Google. *Antigravity Documentation*. https://antigravity.google/ 6. Google Fonts. DotGothic16, Silkscreen, Pixelify Sans (SIL Open Font License). https://fonts.google.com/ 7. Dokumen internal project: `Assets/Docs/GDD_Terbaru.md` (GDD Terpadu v1.6), `Felna_Enemy_AI_System_Spec_v1_1.md`, `Felna_QTE_Variation_Spec_v1.md`, `FELNA_Attribute_Progression_Derived_Stats_Spec_v1.0.md`, `handoff.md`. |
| --- |

# LAMPIRAN

**Lampiran A — AI Production Log**

> Diambil dari riwayat sesi Claude Code dan commit git. Lengkapi atau ganti kolom Prompt dengan kutipan asli jika diperlukan.

| **No** | **Tahap** | **Tool / Model** | **Prompt** | **Output** | **Keputusan** |
| --- | --- | --- | --- | --- | --- |
| 1 | Programming | Claude Code / Antigravity | Inisialisasi struktur project Unity, core loop, data, dan screen manager (29 Okt 2026) | Struktur `Assets/Scripts` (Core, Data, Run, Screens) | Dipakai |
| 2 | Programming | Claude Code | Combat turn-based, Combatant, dan initiative queue | `Battle.cs`, `Combatant.cs`, `BattleTests` | Dipakai, direvisi berkala |
| 3 | Audio | Claude Code | Sistem audio, music library, dan SFX UI sintesis | `MusicManager`, `Sfx.cs`, `MusicLibrary.asset` | Direvisi (loudness, 4 Nov) |
| 4 | Debugging | Claude Code | Perbaiki teks overflow, clipping, dan cursor overlap di Character Creation | Fix layout UI | Dipakai |
| 5 | Programming | Claude Code | Inventory, equipment, dan shop beserta test | `InventorySystem`, `ShopSystem`, `InventoryAndEquipment` tests | Dipakai |
| 6 | Game Design | Claude Code | Konsolidasi dokumen desain menjadi satu GDD | `GDD_Terbaru.md` (sampai v1.6) | Dipakai, direview |
| 7 | Visual / UI | Claude Design + Figma MCP | Buat design system dan layar UI FELNA di Figma, lalu ekspor ke Unity | Komponen, 25+ layar, UXML/USS, `FigmaCatalogBuilder.cs` | Dipakai |
| 8 | Visual | Claude Code (codixel) | Remodel sprite dan animasi hero serta musuh | `Tools/PixelArt/*.js`, sprite di `Resources/` | Direvisi beberapa kali |
| 9 | Game Design | Claude Code | Desain Tutorial Prologue (3 node) | `Tutorial_Prologue_Design.md`, `Prologue.cs` | Dipakai |
| 10 | Debugging | Claude Code | Boss Dungeon 1 timeout di `BalanceSimulation` | Fix simulasi dan tuning | Dipakai |
| 11 | Programming | Claude Code | Roster musuh baru Dungeon 1, Zoroa double turn, dan Harvest Call | `Dungeon1Roster.cs`, handoff Zoroa | Dipakai dengan tuning |
| 12 | Programming | Claude Code | Enemy AI System v1.1 Stage 0–3 | `PriorityBrain`, `UtilityScorer`, blackboard, dan test | Dipakai |
| 13 | Visual | Claude Code + Figma MCP | Desain ikon racial ability, halaman Analysis dengan ikon status | Ikon PNG, layar 22d–22f di Figma | Dipakai |
| 14 | Visual | Claude Code (codixel) | Ikon talent untuk setiap class | Ikon talent di `Resources/Icons` | Dipakai |
| 15 | Programming | Claude Code | Status resistance, attribute progression, dan derived stats | Spec v2.0, kode, dan test | Dipakai |

**Lampiran B — Screenshot Proses**

| **[ TEMPAT GAMBAR / SCREENSHOT ]***Screenshot proses AI / Agent* |
| :---: |

> Saran: screenshot sesi Claude Code (misalnya sesi "New enemy roster implementation") dan Antigravity.

| **[ TEMPAT GAMBAR / SCREENSHOT ]***Screenshot proses game engine* |
| :---: |

> Saran: Unity Editor dengan hierarchy, folder `Assets/Scripts`, dan Game view.

| **[ TEMPAT GAMBAR / SCREENSHOT ]***Screenshot debugging / testing* |
| :---: |

> Saran: Unity Test Runner atau isi `TestResults.txt` (689 passed, 0 failed).

| **[ TEMPAT GAMBAR / SCREENSHOT ]***Screenshot final gameplay* |
| :---: |

> Saran: combat melawan Zoroa dengan panel QTE terlihat.

**Lampiran C — Link Project**

| **Item** | **Link / Lokasi** |
| --- | --- |
| Source Project | [isi link repo GitHub] |
| Playable Build | [isi link build, contoh: itch.io / Google Drive] |
| Video Demo | [isi link YouTube / Drive] |
| Desain UI (Figma) | https://www.figma.com/design/Ix1xBNF6stqYVepdfg6P0P |
