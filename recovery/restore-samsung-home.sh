#!/bin/sh
# Submit as content to the installed root agent.
set -e
printf System::Privileged >/proc/self/attr/current
DB=/opt/dbspace/.app-context.db
sqlite3 "$DB" "PRAGMA journal_mode=PERSIST; BEGIN IMMEDIATE; UPDATE key_filter SET target_selector='package:com.samsung.tv.csfs' WHERE appid='com.samsung.tv.csfs' AND key='XF86Home' AND request='launch' AND args='entry_point:smarthub_key' AND target_selector='package:FreeMyTVio.FreeMyTV'; DELETE FROM managed_app WHERE appid='FreeMyTVio.FreeMyTV'; COMMIT;"
vconftool set -t int -f db/menu/smart_hub/ontvsetting/auto_start 1
v=$(vconftool get memory/appfw/app_context_db_change | sed -n 's/.*value = \([0-9]*\).*/\1/p')
vconftool set -t int -f memory/appfw/app_context_db_change "$((v+1))"
