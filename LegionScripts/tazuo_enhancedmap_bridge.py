"""Bridge TazUO player coordinates + vitals to Enhanced Map (Enhanced Client)."""

import os
import time
import xml.etree.ElementTree as ET

import API


SCRIPT_DIR = API.ScriptPath if os.path.isdir(API.ScriptPath) else os.path.dirname(API.ScriptPath)
TAZUO_ROOT = os.path.abspath(os.path.join(SCRIPT_DIR, os.pardir))
ENHANCED_MAP_DIR = os.path.abspath(
    os.path.join(TAZUO_ROOT, os.pardir, "Enhanced-Map-TazUO")
)
BRIDGE_EXE = os.path.join(ENHANCED_MAP_DIR, "TazUOBridge", "UOSA.exe")
STATS_BRIDGE_EXE = os.path.join(ENHANCED_MAP_DIR, "TazUOBridge", "UOSAStatsStable.exe")
POSITION_LOG = os.path.join(ENHANCED_MAP_DIR, "logs", "pos.log")
ENHANCED_MAP_CONFIG = os.path.join(ENHANCED_MAP_DIR, "config.xml")


def ensure_enhanced_map_config():
    """Keep Enhanced Map pointed at its portable TazUO data folder."""
    try:
        tree = ET.parse(ENHANCED_MAP_CONFIG)
        application = tree.getroot().find("application")
        if application is None:
            raise Exception("sezione application mancante")
        application.set("clienttype", "1")
        application.set("clientpath", ENHANCED_MAP_DIR)
        tree.write(ENHANCED_MAP_CONFIG, encoding="utf-8", xml_declaration=True)
    except Exception as exc:
        API.SysMsg("Enhanced Map bridge: configurazione fallita: " + str(exc), 33)


def ensure_bridge_running():
    try:
        # os.startfile is supported by the Windows IronPython runtime used by
        # TazUO. UOSA / UOSAStatsStable have single-instance guards.
        os.startfile(BRIDGE_EXE)
        if os.path.isfile(STATS_BRIDGE_EXE):
            os.startfile(STATS_BRIDGE_EXE)
        else:
            API.SysMsg("Enhanced Map bridge: manca UOSAStatsStable.exe (niente barre)", 33)
    except Exception as exc:
        API.SysMsg("Enhanced Map bridge: avvio helper fallito: " + str(exc), 33)


def write_position():
    player = API.Player
    if player is None:
        return

    map_index = int(API.GetMap())
    x = int(player.X)
    y = int(player.Y)

    hits = int(player.Hits)
    max_hits = int(player.HitsMax)
    stamina = int(player.Stamina)
    max_stamina = int(player.StaminaMax)
    mana = int(player.Mana)
    max_mana = int(player.ManaMax)

    # Position used by Enhanced Map; vitals consumed by UOSAStatsStable.exe.
    line = "XY:{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}!".format(
        map_index,
        x,
        y,
        hits,
        max_hits,
        stamina,
        max_stamina,
        mana,
        max_mana,
    )
    with open(POSITION_LOG, "w") as output:
        output.write(line)


if not os.path.isdir(os.path.dirname(POSITION_LOG)):
    os.makedirs(os.path.dirname(POSITION_LOG))

ensure_enhanced_map_config()
ensure_bridge_running()
API.SysMsg("Enhanced Map bridge avviato", 68)

while not API.StopRequested:
    API.ProcessCallbacks()
    try:
        write_position()
    except Exception:
        pass
    time.sleep(0.10)
