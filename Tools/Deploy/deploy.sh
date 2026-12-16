#!/bin/sh
# Build the relay (Server/) and install or update it on the server, from the PC (Git Bash).
# Needs the .NET 10 SDK and the box's SSH key (KEY below; never in this repository).
#
# usage: sh Tools/Deploy/deploy.sh      (restarts kord-relay: everyone in a room is dropped and reconnects)
set -eu
HERE=$(cd "$(dirname "$0")" && pwd)
ROOT=$(cd "$HERE/../.." && pwd)
[ -f "$HERE/local.env" ] && . "$HERE/local.env"
BOX=${KORD_BOX:?set KORD_BOX=user@host in Tools/Deploy/local.env}
KEY=${KORD_KEY:?set KORD_KEY=<ssh key file> in Tools/Deploy/local.env}
STAGE=/root/kord-relay-deploy

dotnet run --project "$ROOT/Server/Tests" -c Release
dotnet publish "$ROOT/Server/Source" -c Release -r linux-x64 --self-contained \
  -p:PublishSingleFile=true -p:PublishTrimmed=true -p:DebugType=none -o "$ROOT/Server/Publish" --nologo -v q

ssh -i "$KEY" "$BOX" "rm -rf $STAGE && mkdir -p $STAGE"
scp -q -i "$KEY" "$ROOT/Server/Publish/kord-relay" "$HERE/install.sh" "$HERE/Systemd/kord-relay.service" "$BOX:$STAGE/"
ssh -i "$KEY" "$BOX" "sh $STAGE/install.sh; rm -rf $STAGE"
