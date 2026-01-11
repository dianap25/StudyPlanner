import { useEffect, useState } from "react";

export default function AdminPanelPage() {
  const [isRunning, setIsRunning] = useState(false);
  const [seconds, setSeconds] = useState(0);
  const [message, setMessage] = useState("");

  useEffect(() => {
    let timer: number;

    if (isRunning) {
      timer = window.setInterval(() => {
        setSeconds((s) => s + 1);
      }, 1000);
    }

    return () => clearInterval(timer);
  }, [isRunning]);

  const check = setInterval(async () => {
    const res = await fetch("/api/sync/running");
    const running = await res.json();

    if (!running) {
      setIsRunning(false);
      setMessage("Synchronization finished.");
      clearInterval(check);
    }
  }, 2000);


  const startSync = async () => {
    setMessage("");
    setSeconds(0);
    setIsRunning(true);

    await fetch("/api/sync/start", { method: "POST" });
  };

  const cancelSync = async () => {
    await fetch("/api/sync/cancel", { method: "POST" });
    setIsRunning(false);
    setMessage("Synchronization cancelled.");
  };

  return (
    <div style={{ padding: 30 }}>
      <h1>Admin Panel</h1>

      {!isRunning && (
        <button onClick={startSync}>
          Begin USOS synchronization
        </button>
      )}

      {isRunning && (
        <>
          <p>Duration: {seconds}s</p>
          <button onClick={cancelSync}>Cancel</button>
        </>
      )}

      {message && <p>{message}</p>}
    </div>
  );
}
