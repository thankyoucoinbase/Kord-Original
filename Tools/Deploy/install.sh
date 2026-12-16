#!/bin/sh
# Install or update Kord's relay on the server (shared with other services). Run as root from the folder
# deploy.sh uploaded. Touches only /opt/kord-relay, user kord-relay, the kord-relay unit and the ufw rule commented
# "Kord relay". The previous binary is kept as kord-relay.prev.
set -eu
SRC=$(cd "$(dirname "$0")" && pwd)
ROOT=/opt/kord-relay

id kord-relay >/dev/null 2>&1 || useradd --system --home-dir "$ROOT" --shell /usr/sbin/nologin kord-relay
mkdir -p "$ROOT"
systemctl stop kord-relay 2>/dev/null || true
[ -f "$ROOT/kord-relay" ] && mv "$ROOT/kord-relay" "$ROOT/kord-relay.prev"
install -m 755 "$SRC/kord-relay" "$ROOT/kord-relay"
install -m 644 "$SRC/kord-relay.service" /etc/systemd/system/
ufw status | grep -q "^7777/udp .*Kord relay" || ufw allow 7777/udp comment "Kord relay" >/dev/null

systemctl daemon-reload
systemctl enable --now kord-relay
sleep 2
systemctl --no-pager --lines=3 status kord-relay
