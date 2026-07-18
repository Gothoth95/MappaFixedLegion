# MappaFixedLegion

Pacchetto Enhanced Map + bridge TazUO/Legion con barre HP/Stamina/Mana funzionanti.

## Contenuto

- `Enhanced-Map-TazUO/` — mappa portable + `TazUOBridge` (`UOSA.exe`, `UOSAStatsStable.exe`)
- `LegionScripts/tazuo_enhancedmap_bridge.py` — script Legion da mettere in TazUO

## Installazione

1. Copia `Enhanced-Map-TazUO` dove preferisci (es. accanto alla cartella TazUO).
2. Copia `LegionScripts/tazuo_enhancedmap_bridge.py` in `TazUO/LegionScripts/`.
3. Struttura consigliata:

```text
TAZUO/
  TazUO/
    LegionScripts/
      tazuo_enhancedmap_bridge.py
  Enhanced-Map-TazUO/
    EnhancedMap.exe
    TazUOBridge/
      UOSA.exe
      UOSAStatsStable.exe
```

4. Avvia Enhanced Map.
5. In TazUO avvia lo script `tazuo_enhancedmap_bridge`.

Lo script scrive `logs/pos.log` (posizione) e avvia `UOSAStatsStable.exe` che invia i vitali a Enhanced Map.

## Note

- `config.xml` nel repo non contiene credenziali di login EM Server.
- `UOSA.exe` è gestito con Git LFS (>100 MB).
