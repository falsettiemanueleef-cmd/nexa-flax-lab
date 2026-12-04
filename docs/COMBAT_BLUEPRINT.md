# ARENA OF THE OBSCURE — M.M.A. / Mixed Mortal Arts
# Combat blueprint V1 — 2026-12-04

## Vincoli
Solo ramo work-flax-character-production. Main e repository nexa-arena intatti; zero spese. Android prima, Windows seconda, iOS terza; console escluse. Cross-play e progressione condivisa obiettivi futuri. Stile dark fantasy realistico, non anime; obiettivo grafico superiore a MLBB da dimostrare. Riferimenti MLBB per controlli e combattimento, Neverland per fluidità e abilità, Diablo Immortal per resa realistica. Niente copia di codice/asset proprietari. Logo e 5 concept privati fuori dal repo pubblico.
Le indicazioni negli screenshot forniti dall'utente (GAS, state machine, skillshot, shader, ottimizzazione mesh) sono principi architetturali da adattare a Flax; URP e Shader Graph sono strumenti Unity, non dipendenze del progetto.

## Stato reale
Combat.cs: simulazione 60 Hz, movimento analogico, lock e priorità distanza/direzione, tre attacchi, dash, skill 1/2, ultimate, cooldown, hit e dead, collisioni semplificate, confine circolare. Valori provvisori per Guerriero, hard-coded; modularizzazione non ancora completata.
CI 47230705875: Windows e Linux success, macOS cancellato; non prova esportazione iOS.
Run Flax 47232067648: compilazione engine e acquisizione asset riuscite; precompilazione script fallita CS1069 System.Numerics.Vector2 (assembly System.Numerics.Vectors non referenziata). Nessun gameplay generato. Correggere dipendenza prima di nuovo test.
Knight CC0 calibrazione: 59281 triangoli, 22 ossa, 9 clip; non concept definitivo.

## Architettura target
InputAdapter -> InputFrame -> simulazione a passo fisso -> CombatEvents -> Animation/VFX/Audio/UI/Camera. Render interpolato, non fonte autorevole di danni. Separare dati immutabili (HeroDefinition, AbilityDefinition, EffectDefinition) dallo stato runtime (FighterState, AbilityState, ActiveEffect). Nessuna dipendenza da API grafiche nel core. Catalogo versionato JSON con validazione range e ID unici.
HeroDefinition: classe, raggio corpo, HP/mana, attacco fisico/magico, difese, velocità, critico, penetrazione, resistenza CC, CDR, rig, weapon socket, animazioni e 4 abilità + dash. Progressione ed equip separati dalle regole del combat.
AbilityDefinition: ID, costo, tipo targeting, raggio, geometria, cast/windup/active/recovery, cooldown, danni e scaling, effetti, interruptibility, clip/marker, VFX/SFX. Abilità non devono richiedere nuove classi C# per ogni eroe. Statistiche e durate bilanciate mediante dati e test, non definitive.
State machine: Idle, Walk, Run, Attack1/2/3, Dash, Dodge, Cast1/2, Ultimate, Hit, Stunned, Dead. Transizioni e priorità esplicite; death prevale, stun blocca azioni, cancellazione e buffer controllati, nessun hit duplicato. Buffer input iniziale 180 ms da tarare.
Targeting: lock manuale, nearest, lowest HP opzionale, mira direzionale, coni/cerchi/linee, proiettili con collisione swept, filtri team e LOS. Priorità deterministica, aim assist regolabile. Auto-avvicinamento controllato quando fuori portata. 
Damage pipeline: validazione colpo -> tipo e scaling -> difesa/penetrazione -> critico -> scudo -> HP -> effetti e death; eventi unici. Buff/debuff: stun, slow, bleed/DoT, silence, shield, lifesteal, mana drain; stacking e durata espliciti. Mana e cooldown server-authoritative nel futuro PvP. 
Camera: obliqua orizzontale, follow interpolato, inquadra combattenti pertinenti, zoom limitato, no occlusioni; stessa giocabilità mobile/PC. Input touch a sinistra joystick, a destra attacco/dash/2 skill/ultimate con indicatori direzionali, equivalente mouse/tastiera e gamepad.

## Archetipi — proposta da bilanciare
Tank: martello e scudo, alto e massiccio; combo pesante, carica, guardia, ultimate Frattura del bastione.
Guerriero: grande spada, atletico, armatura realistica; combo tre colpi, dash, fendente direzionale, colpo ad area, ultimate Tempesta cremisi.
Assassino: doppie lame viola, snello, rapido; combo breve, scatto, colpo alle spalle/ombra, ultimate Danza del vuoto.
Mago: bastone arcano, veste realistica; proiettile magico, sigillo ad area, controllo, ultimate Eclissi arcana.
Tiratore: fucile energetico dark fantasy; mira, rinculo e raffiche, riposizionamento, ultimate Raggio del crepuscolo.
Roster finale almeno 10 eroi, 2 per classe, progressione divina separata. Iniziare solo Guerriero, prototipo contro nemico.

## Arena e modalità
Arena circolare di pietra, centro per combattimento, anello esterno, ingressi e coperture non bloccanti la camera. Raggio prototipo 18 m; dimensione finale da testare. Survival a ondate e Domination 5v5; layout simmetrico e obiettivi ancora da bilanciare. Niente corsie MOBA obbligatorie. Spawn separati, navigazione e collisioni coerenti con geometria.

## Grafica e animazione
Mesh realistiche con LOD e normal map; PBR, roughness/metallic, ombre di contatto, tessuti, capelli e socket armi. Ottimizzare topologia mantenendo silhouette e dettaglio, non confondere low-poly efficiente con stile cartoon. Shader Flax, mesh semplici per trail, slash, decal, particelle e indicatori; pooling e limiti overdraw. Effetti attivati da eventi simulazione, sincronizzati con clip; non danni basati su VFX. Blend idle/walk/run, attacchi distinti, dash, hit, defeat; retarget verificato, piedi a terra, assenza clipping. Profili scalabili mobile/PC, ombre/luci/risoluzione/texture/LOD configurabili. Obiettivo 60 FPS e minimo 30 su hardware target reale; misurare frame time, memoria e stabilità termica. Non confondere llvmpipe con GPU Android.

## Multiplayer futuro
Server autorevole, input con tick e sequenza, snapshot, interpolazione e prediction/reconciliation; verificare lag, duplicati, disconnessione, anti-cheat e compatibilità versioni. Non ancora implementato. Valutare Arizona Framework MIT e moduli MOBA CSharp Unity MIT dopo compilazione e verifica dipendenze; no import indiscriminato.
 
## Milestone e gate
M0: unit test core e compilazione Flax senza CS1069.
M1: scena nativa con due attori, moveset effettivo, danni/eventi verificati, camera, clip di prova ispezionate.
M2: vertical slice Guerriero originale, arena circolare, 3 combo, dash, 2 skill e ultimate, HUD, VFX, input reale. MP4 >=30 s, 720p minimo, a schermo intero senza editor, verifica visiva e confronto con reference. Nessun filmato generato artificialmente spacciato per gioco. 
M3: APK debug e build Windows giocabili, test reali; iOS solo dopo toolchain e firma disponibili. 
M4: ampliare roster e PvE/PvP dopo approvazione qualitativa del Guerriero.
Test: range, team, cooldown, buffer, combo, stun, mana, targeting, proiettili, danni simultanei, death, arena boundary, input equivalence, prestazioni. Risultati in risultati/ con log, screenshot, artifact e problemi aperti. Non dichiarare qualità/feature raggiunte senza evidenza.
