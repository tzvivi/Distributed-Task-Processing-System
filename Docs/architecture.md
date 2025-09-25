
# High-level Architecture

Components:
- **Client** — submits tasks, polls or waits for results.
- **Server** — accepts tasks, manages Task Queue, dispatches tasks to Workers, stores results, exposes monitoring API.
- **Worker** — connects to Server, receives tasks, executes and returns results.
- **Dashboard (optional)** — connects to Server's monitoring API to display metrics.


### ASCII Diagram

```
+--------+      TCP       +----------------------+      TCP      +--------+
| Client |  ---------->   |      Server          |  --------->   | Worker |
+--------+  <----------   | (Queue + Dispatcher) |  <---------   +--------+
   |                    |                      |                |
   |<-- get result ---  |                      |                |

Dashboard <-- HTTP/WS --> Server (metrics endpoint)
```

### Key modules inside Server
- **ConnectionListener** — accepts socket connections from Clients and Workers.
- **ProtocolHandler** — frames, parses and serializes messages.
- **TaskQueue** — thread-safe queue (BlockingCollection / ConcurrentQueue + semaphore).
- **Dispatcher** — assigns tasks to Workers using allocation strategy (round-robin / least-loaded).
- **ResultStore** — temporary storage of task results (in-memory, persisted later).
- **Monitoring / Metrics** — exposes counters (pending, in-progress, completed, failed) via HTTP or WebSocket.