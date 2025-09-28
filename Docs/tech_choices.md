# Technology Choices

- **Language / Framework:** C# (.NET 8 LTS) — cross-platform (Windows + Linux)
- **Networking:** TCP using async/await with `TcpListener` / `TcpClient`. Reliable, cross-platform, easy integration with Tasks/Channels.
- **Framing:** 4-byte length prefix (big-endian) to allow multiple JSON messages on stream.
- **Serialization:** JSON (`System.Text.Json`) — simple, human-readable, cross-platform. Can switch to Protobuf/MessagePack later for performance if needed.
- **Queue / Concurrency:** Task Parallel Library (TPL) with `Channels` for thread-safe producer/consumer pattern.
- **Worker concurrency:** `async/await` Tasks + Channels to efficiently manage multiple concurrent Workers.
- **Persistence:** Files (CSV) for storing metrics/results — simple, cross-platform, no external DB required. Can upgrade to SQLite later if needed.
- **Dashboard / UI:** **Web UI (Blazor Server or Blazor WebAssembly)** — fully cross-platform, runs in browser on Windows/Linux, easy to develop and debug. Alternative: Avalonia for a cross-platform desktop app if preferred.
- **Logging:** **Serilog** — structured logs, supports console + file + optional remote sinks, cross-platform compatible.
- **Testing Framework:** **xUnit** — cross-platform unit testing, integrates easily with CI/CD.
- **Load / Stress Testing:** Custom scripts to generate tasks and simulate multiple Workers, flexible for both Windows and Linux environments.
- **Deployment / DevOps:** `dotnet CLI` for build/run/test; Docker optional for consistent cross-platform execution.