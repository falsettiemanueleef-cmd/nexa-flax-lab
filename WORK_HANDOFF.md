# NEXA ARENA — incarico operativo Work

## Vincoli e avvio
Lavora esclusivamente nel repository https://github.com/falsettiemanueleef-cmd/nexa-flax-lab sul ramo già esistente `work-flax-character-production`. Verifica il checkout prima di qualsiasi scrittura. Non modificare main, non fare merge, non cancellare lavoro precedente. Il repository originale https://github.com/falsettiemanueleef-cmd/nexa-arena è soltanto consultabile, non modificarlo. Budget aggiuntivo 0 EUR: nessun servizio a pagamento, crediti o GPU a pagamento. L'utente dispone solo di smartphone Android; nessuna procedura che richieda PC locale. Non pubblicare immagini concept originali o altri asset privati nel laboratorio pubblico. Usa soltanto asset con licenza verificata. Non copiare asset proprietari di videogiochi.

## Obiettivo
Realizzare una vera demo dark fantasy del Guerriero in Flax Engine, verificando soprattutto qualità grafica, anatomia, rig, animazioni scheletriche, moveset, effetti, telecamera e compatibilità Android. Riferimenti qualitativi: Diablo Immortal per grafica/materiali/atmosfera, Mobile Legends Bang Bang per camera e controlli, League of Legends per distinzione delle classi, Genshin Impact per spettacolarità. Non sono asset da riprodurre o copiare.

## Stato verificato prima del passaggio
- Flax Linux editor 1.13.7014.1 compilato, rendering Vulkan software CPU (llvmpipe), nessuna GPU fisica verificata.
- Test grafico: https://github.com/falsettiemanueleef-cmd/nexa-flax-lab/actions/runs/47125927041. Nove segmenti MP4 da 10 s, ma risultato precedente mostrava interfaccia editor/ingresso statico; NON è demo combattimento.
- Audit modello pubblico CC0: https://github.com/falsettiemanueleef-cmd/nexa-flax-lab/actions/runs/47139342421. Knight GLB di anymove, 9.711.192 byte, 59.281 triangoli, 22 ossa, 3 texture, 9 clip (Idle, Walk, Walk_Root, Run, Run_Root, Attack, Hit, Jump, Kick). CLI verificata: npx --yes @patchgg/cli@2.1.0 assets add anymove:knight --to assets. SHA256 5b9423de432bd50be3e8dde47c969043af3b7d654bb045d4e7820015f8fb1ff3. Conservare credits e licenza. Modello provvisorio non corrispondente al concept.
- Ultima integrazione: https://github.com/falsettiemanueleef-cmd/nexa-flax-lab/actions/runs/47140151795. Conclusione FAILURE. Build motore, acquisizione modello, precompilazione script OK. Nel log di esecuzione è presente NEXA_MODELS_READY, ma lo step runtime fallisce e non risultano marker NEXA_PLAY effettivi nei log ispezionati. Nove MP4 diagnostici creati, non convalidati visivamente. Scaricare artifact e log integrali; non presentare video come gameplay finché non ispezionati. Ipotesi da verificare: gating Editor.IsPlayMode, caricamento scena e Tick; non assumere causa senza prova. Controllare anche posizione personaggio Y=10000, illuminazione, scala, camera e inquadratura. 
- Workflow utili: .github/workflows/flax-vulkan-test.yml, .github/workflows/character-asset-preflight.yml, .github/workflows/character-flax-preview.yml. Il ramo secondario contiene quest'ultimo workflow. Conservare i precedenti risultati.
- Problemi già risolti: gio/gio.h richiede libglib2.0-dev; xdpyinfo richiede x11-utils; zenity e dbus-x11 per picker; argomento Linux assoluto deve essere "-project=$PROJECT" (parser Flax); precompilare GameEditorTarget e usare -skipcompile per evitare crash di reload; LP_NUM_THREADS=2, Xvfb/openbox, cattura ffmpeg. Non ripetere inutilmente build identiche.
- Evitare conflitti con main: qualsiasi nuovo workflow o modifica deve partire dal ramo dedicato; trigger push limitato a tale ramo.

## Reference artistiche
Cinque immagini originali già fornite nella conversazione di regia, raccolte nel pacchetto NEXA_ARENA_Flax_Reference_Pack.zip. NON sono state caricate in questo repository pubblico. Recuperarle soltanto da allegati/fonti private autorizzate se accessibili; in assenza delle immagini procedere con le descrizioni senza dichiarare fedeltà visiva verificata.
- Tank: molto alto e massiccio, armatura pesante, martello e scudo monumentale, cariche, impatti pesanti.
- Guerriero: atletico, armatura dark fantasy, grande spada, fendenti e combo, assalto e ultimate cremisi. Priorità prototipo.
- Assassino: snello e agile, doppie lame viola, scatti e colpi multipli.
- Mago: maestoso, veste arcana dettagliata, bastone, sfere oscure, sigilli e area magic.
- Tiratore: fucile lungo energetico viola, postura distinta dal mago, rinculo e raffiche, movimento tattico.
Differenze reali in silhouette, altezza, proporzioni, costumi, armi e stile di movimento. Palette rosso/viola/nero/acciaio/oro antico. Il modello Knight è solo calibrazione.

## Produzione
1. Ispeziona repository, stato del ramo e log, recupera il lavoro che funziona. Diagnostica l'ultimo fallimento; correggi e testa autonomamente. Preferisci compilazione riutilizzabile/cache ragionevole, sempre senza spese.
2. Dimostra playback nativo di idle, walk, run, attack, hit con camera e registrazione. Poi passa a una scena dedicata, non la schermata di ingresso del sample. Verifica visivamente che l'attore sia visibile, animato, correttamente illuminato e appoggiato al terreno.
3. Produci Guerriero quanto più fedele al concept possibile: mesh dettagliata, PBR, texture/normal map, armatura metallica, spada correttamente impugnata, tessuti/capelli/mantello coerenti, ombre/riflessi/particellari e ambiente dark fantasy. Evitare primitivi come personaggio finale. Asset originali o licenza compatibile; indica esplicitamente eventuali sostituzioni.
4. Moveset: idle, camminata, corsa, svolta, combo almeno tre attacchi, dash, schivata, skill 1, skill 2, ultimate, hit reaction, sconfitta. Transizioni naturali, niente foot sliding evidente, armi sospese, gambe deformate o compenetrazioni. Hitbox, danni, barre vita, feedback impatti, cooldown. Avversari reali in scena; nessuna semplice animazione finta spacciata per gameplay.
5. Camera orizzontale mobile action arena: segue PG, inquadra avversari coinvolti, adattamento distanza fluido. Joystick virtuale, attacco base, dash, 2 abilità, ultimate. Ottimizzazione Android: target 30 FPS minimo, 60 desiderato, da verificare su hardware reale; nessuna affermazione non misurata.
6. Consegna video MP4 autentico >=30 secondi, almeno 720p, preferibilmente 1080p, senza editor. Mostra dettaglio personaggio e arma, corsa, combattimento, combo, dash, abilità, ultimate e camera dinamica. Non usare filmati altrui, immagini animate o video AI spacciati per gameplay. Ispeziona fotogrammi e movimento effettivo, non soltanto status verde. Se possibile APK Android debug installabile, pagamenti reali disattivati. Distinguere software Vulkan CPU da prestazioni Android.
7. Solo dopo un Guerriero soddisfacente, estendi a Tank, Assassino, Mago e Tiratore. Non dichiarare qualità equivalente ai riferimenti senza evidenza.

## Autonomia e consegna
Analizza log, consulta sorgenti ufficiali, correggi cause, ripeti test motivati, verifica risultati. Non chiedere conferme per ogni intervento reversibile già autorizzato; fermati davanti a spese o azioni fuori perimetro. Se risorse impediscono risultato, consegna il massimo reale con blocchi espliciti, non inventare. Usa Codex e GitHub Actions se effettivamente disponibili nel tuo ambiente. 
Salva codice sul solo ramo dedicato. Organizza `risultati/` con rapporto QA, screenshot reali, link artifact MP4 e APK se generata, licenze, commit e blocchi. Evita binari enormi nel git; preferisci artifact gratuiti indicando scadenza. Aggiorna questo WORK_HANDOFF.md con stato e link finali per ripresa della regia. Non effettuare merge. 
