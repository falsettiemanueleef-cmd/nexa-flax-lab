# ARENA OF THE OBSCURE — laboratorio O3DE
Ripresa del 4 dicembre 2026. Lavorare in `lab-o3de`. Il documento omonimo alla radice descrive il laboratorio Flax storico. Per O3DE iniziare qui e consultare [stato](PRODUCTION_STATUS.md), [prove](TEST_RESULTS.md), [diario](TECHNICAL_LOG.md), [licenze](ASSET_LICENSES.md) e [prossimi passi](NEXT_STEPS.md).

Ultimo test recuperato: #7, commit 74aeca30aafcbd26e49f2307e414ea99b9fa8a6e. Lo stack di #6 individua l'asserzione della coda grafica nel deallocatore HPHA. #7 conferma la presentazione Vulkan e termina con SIGSEGV. La causa a livello di singola istruzione driver resta aperta. Al recupero tutte e sette le esecuzioni erano terminate. I due estratti diagnostici sono in docs/evidence.

Prima della prossima modifica leggere il ramo remoto e lo stato Actions. Confrontare una sola variabile grafica per esecuzione. Il launcher nativo e la scena minima sono i prossimi traguardi dopo la diagnosi. Prima di ampliare il gioco, consegnare il filmato di combattimento e attendere la valutazione grafica.

4 dicembre 2026 18:43 UTC. Recupero verificato in b06ea7bed1458394bfdf6fd8807d9281a1b60ea3. Il commit successivo modifica o3de-lab.yml per provare il solo ICD di Ubuntu Noble release (Mesa 24.0.5) a fianco del driver di sistema. Cercare il run per SHA e leggere editor-stdout.log e l'eventuale editor-ticks.txt. Lo script Python attesta otto frame del ciclo editor. La prova della scena nativa richiede separatamente il GameLauncher.

## 2026-12-06 — standalone hypothesis 1
Commit 1130ef372c2057e1a069a66e6fb038a1d22e3991 replaces editor execution with SDK O3DE.GameLauncher and AssetProcessorBatch, retaining Mesa 24.0.5. Run #8 47400755040/job/145278227114 showed SIGINT, HpAllocator::tree_free and DeviceFence::WaitOnCpu; root cause unproven. New diagnostic is not yet validated. Inspect asset processor and launcher logs, verify actual frames, no duplicate run. Maximum three distinct hypotheses. Core dump collection and source feature comparison remain incomplete. No gameplay or Android claims.
