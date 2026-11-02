# AGENTS.md — Aturan Kerja di Repo drift-master

Repo ini adalah proyek **Unity 6 (6000.x) bernama drift-master** (genre drift/racing). Ikuti aturan berikut untuk **setiap chat baru** di repo ini.

## Aturan Wajib

### 1. Baca file lewat MCP Unity

- Untuk membaca isi script/asset, gunakan tools MCP Unity:
  - `unity_script_read` — baca isi file `.cs` dari project (path relatif ke project, contoh: `Assets/Scripts/Player/CarController.cs`)
  - `unity_asset_list` / `unity_search_assets` — cari dan daftar asset
  - `unity_project_info` — info project, versi Unity, render pipeline, packages
  - `unity_editor_state` — state editor saat ini (play mode, scene aktif)
- Jangan mengandalkan pembacaan file biasa untuk konten asset Unity; utamakan MCP Unity.

### 2. Akses engine lewat MCP Unity bila diperlukan

Saat perlu interaksi dengan Unity Editor, gunakan tools MCP Unity:

- `unity_editor_ping` / `unity_editor_state` — cek koneksi & state editor
- `unity_console_log` / `unity_get_compilation_errors` — cek error kompile & console (utamakan `unity_get_compilation_errors` untuk masalah compile)
- `unity_play_mode` — play/pause/stop
- `unity_gameobject_create` / `unity_gameobject_info` / `unity_gameobject_delete` — kelola GameObject
- `unity_component_add` / `unity_component_set_property` / `unity_component_set_reference` — kelola komponen & wiring referensi
- `unity_scene_save` — simpan scene (selalu simpan scene setelah perubahan struktural)
- `unity_execute_code` — eksekusi C# editor bila tool khusus tidak tersedia
- `unity_undo_last` / `unity_undo` — batalkan perubahan bila perlu
- Jika ada banyak instance Unity, gunakan `unity_list_instances` lalu `unity_select_instance`, dan sertakan `port` di setiap panggilan.

### 3. Script & arsitektur yang rapih

Gunakan skill yang tersedia untuk memandu kerja:

- **Sebelum fitur baru / pekerjaan kreatif**: muat skill `brainstorming` dulu.
- **Tugas multi-langkah**: buat rencana dengan `writing-plans`, eksekusi dengan `executing-plans`.
- **Arsitektur Unity**: ikuti skill `unity-arch-foundations` (SSOT, SOLID, lifecycle separation, hindari overengineering & hidden coupling).
- **Pola**: gunakan skill yang sesuai — `unity-state-management` (FSM/State Machine), `unity-decoupling-events` (event channels), `unity-spawn-performance` (pooling/factory/flyweight), `unity-gameplay-modifiers` (modifier/strategi), `unity-ui-architecture` (MVP/MVVM), `unity-audio-architecture` (audio event & DSP scheduling).
- **Desain game**: `identify-core-loops`, `deconstruct-mechanics`, `game_balance`, `designing-ftue`, `kihon-kata-kumite` (sesuai kebutuhan).

Prinsip penulisan script:

- Satu file = satu kelas utama, namai file sesuai nama kelas.
- Gunakan namespace yang konsisten dengan struktur folder yang ada.
- Header/summary XML pada class publik.
- Utamakan referensi yang di-wire via Inspector/serialized field; jangan `FindObjectOfType`/singleton berlebihan.
- Setelah menulis/mengubah script, cek kompile error via `unity_get_compilation_errors` dan bersihkan error yang muncul.

## Struktur Project (singkat)

- `Assets/Scripts/` — semua kode C#
- `Assets/Materials/` — material (Car, Coin, TrackA, TrackB)
- `Assets/Scenes/` — scene game
- `Assets/InputSystem_Actions.inputactions` — Input System actions
- Render pipeline: URP

## graphify

This project has a knowledge graph at graphify-out/ with god nodes, community structure, and cross-file relationships.

When the user types `/graphify`, use the installed graphify skill or instructions before doing anything else.

Rules:
- When graphify-out/graph.json exists, run `graphify query "<question>"` before your first grep, search or source-file read for a codebase question, and put this rule in every subagent prompt that explores code. Read raw files only for lines the graph or an earlier read already located. Use `graphify path "<A>" "<B>"` for relationships and `graphify explain "<concept>"` for focused concepts. These return a scoped subgraph, usually much smaller than GRAPH_REPORT.md or raw grep output.
- Dirty graphify-out/ files are expected after hooks or incremental updates; dirty graph files are not a reason to skip graphify. Only skip graphify if the task is about stale or incorrect graph output, or the user explicitly says not to use it.
- If graphify-out/wiki/index.md exists, use it for broad navigation instead of raw source browsing.
- Read graphify-out/GRAPH_REPORT.md only for broad architecture review or when query/path/explain do not surface enough context.
- After modifying code, run `graphify update .` to keep the graph current (AST-only, no API cost).
- A committed graphify-out/graph.json is rewritten whole on every build, so a large diff to it in a pull request is expected. Do not flag it as churn or suggest skipping the graph rebuild or its hooks.
