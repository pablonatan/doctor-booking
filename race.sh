#!/bin/bash
# Sends 20 bookings for the same slot at the same time and counts the answers.
# Usage: ./race.sh 10   (10 = the slot id)
SLOT=$1
seq 1 20 | xargs -P 20 -I{} sh -c '
  curl -s -o /dev/null -w "%{http_code}\n" \
    -X POST http://localhost:5238/api/v1/appointments \
    -H "Content-Type: application/json" \
    -H "X-Member-Id: $(( {} % 2 + 1 ))" \
    -d "{\"slotId\": '"$SLOT"'}"' | sort | uniq -c