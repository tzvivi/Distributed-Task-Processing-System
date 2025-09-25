# Use Cases — Distributed Task Processing System

## UC1 – Client submits Task
**Actor:** Client
**Preconditions:** Client connected to Server
**Flow:**
1. Client creates Task object with `task_id` and metadata.
2. Client serializes Task (JSON) and sends to Server over TCP.
3. Server acknowledges receipt (ACK).
4. Server enqueues Task into Task Queue.

**Postconditions:** Task stored in queue, ACK sent to client.

---

## UC2 – Worker executes Task
**Actor:** Worker
**Preconditions:** Worker connected and registered with Server
**Flow:**
1. Worker requests Task from Server (pull) or Server assigns Task (push).
2. Server dequeues Task and sends it to Worker.
3. Worker executes Task (CPU/IO work).
4. Worker sends Result object to Server.
5. Server marks Task as completed and stores result temporarily.

**Postconditions:** Result stored and available for Client retrieval.

---

## UC3 – Client retrieves Result
**Actor:** Client
**Flow:**
1. Client requests status/result for `task_id`.
2. Server returns `status` (pending/in-progress/completed/failed) and result if available.

---

## UC4 – Failure handling
**Scenarios:**
- Worker fails during execution: Server detects timeout/connection loss → marks Task as unassigned and requeues (increment retry counter).
- Task exceeds max retries → mark as `failed` and store error info.