# ARENA OF THE OBSCURE — laboratorio O3DE
Ripresa del 4 dicembre 2026. Lavorare in `lab-o3de`. Il documento omonimo alla radice descrive il laboratorio Flax storico. Per O3DE iniziare qui e consultare [stato](PRODUCTION_STATUS.md), [prove](TEST_RESULTS.md), [diario](TECHNICAL_LOG.md), [licenze](ASSET_LICENSES.md) e [prossimi passi](NEXT_STEPS.md).

Ultimo test recuperato: #7, commit 74aeca30aafcbd26e49f2307e414ea99b9fa8a6e. Lo stack di #6 individua l'asserzione della coda grafica nel deallocatore HPHA. #7 conferma la presentazione Vulkan e termina con SIGSEGV. La causa a livello di singola istruzione driver resta aperta. Al recupero tutte e sette le esecuzioni erano terminate. I due estratti diagnostici sono in docs/evidence.

Prima della prossima modifica leggere il ramo remoto e lo stato Actions. Confrontare una sola variabile grafica per esecuzione. Il launcher nativo e la scena minima sono i prossimi traguardi dopo la diagnosi. Prima di ampliare il gioco, consegnare il filmato di combattimento e attendere la valutazione grafica.
