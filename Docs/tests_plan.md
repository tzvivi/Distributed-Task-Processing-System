# Initial Tests Plan (Week 1)

## Unit Tests
- Queue operations: enqueue, dequeue, concurrency behavior.
- Protocol framing: message length prefix + JSON parsing.

## Integration Tests
- Server + single Worker: submit Task -> worker executes -> result returned.
- Server + multiple Workers: ensure tasks distributed.

## Manual Tests
- Connect a test Client (console) and submit a simple Task.
- Simulate Worker crash: kill worker process during execution and validate requeue.

## Metrics to capture
- Task latency (submit -> complete)
- Queue length over time
- Worker CPU/RAM (optional)