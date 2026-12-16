# Deploy

Kord's relay (`Server/`) on a server shared with other services. It is its own environment
there: user `kord-relay`, folder `/opt/kord-relay`, unit `kord-relay`, ufw rule commented `Kord relay`. Capped (1 core,
512 MB, CPUWeight 20, nice 10) so the others always come first; it uses about 15 MB.

| Name | Value |
|---|---|
| Host and SSH key | `KORD_BOX` and `KORD_KEY` in `Tools/Deploy/local.env` (git-ignored, never committed) |
| Port | UDP 7777, the game's own default |
| Address the game reads | `server-original.txt`, linked in `VersionCheck.cs` |

## Files

| File | Does |
|---|---|
| `deploy.sh` | from the PC (Git Bash): runs the relay's checks, builds it for Linux, uploads it, runs `install.sh`. Restarts the relay |
| `install.sh` | on the box: user, folder, binary (the old one kept as `kord-relay.prev`), unit, firewall |
| `Systemd/kord-relay.service` | the unit |

## On the box

```sh
systemctl status kord-relay
journalctl -u kord-relay -f          # joins and leaves, no addresses
```

Back to the previous version: stop the unit, `mv kord-relay.prev kord-relay` in `/opt/kord-relay`, start it.

Remove: `systemctl disable --now kord-relay && rm /etc/systemd/system/kord-relay.service && systemctl daemon-reload`,
then `/opt/kord-relay`, the user and the ufw rule.
