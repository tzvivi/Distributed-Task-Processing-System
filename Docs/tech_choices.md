# Technology Choices

- **Language:** C# (.NET 7/8)
- **Networking:** TCP with async/await using `TcpListener` / `TcpClient` or `Sockets` for low-level control.
- **Framing:** 4-byte length prefix (big-endian) to allow multiple JSON messages on stream.
- **Serialization:** `System.Text.Json` (fast, built-in) or `Newtonsoft.Json` if needed.
- **Queue:** `BlockingCollection<T>` (backed by `ConcurrentQueue<T>`) for thread-safe producer/consumer.
- **Worker concurrency:** `Task` + `ThreadPool` or custom `SemaphoreSlim` to limit parallelism per Worker.
- **Persistence (later):** SQLite for lightweight metrics/results storage.
- **Dashboard:** WPF for desktop monitoring or a simple HTTP server with a React/Vue frontend if preferred.
- **Logging:** `NLog` or `Serilog` (I recommend Serilog for structured logs).