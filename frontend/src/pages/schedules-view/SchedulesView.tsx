import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import type { ISchedule } from "./ScheduleItem";
import { ScheduleService } from "../../services/ScheduleService";
import ScheduleItem from "./ScheduleItem";

export default function SchedulesView() {
  const [schedules, setSchedules] = useState<ISchedule[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const navigate = useNavigate();

  const fetchSchedules = async () => {
    setLoading(true);
    setError("");

    try {
      const data = await ScheduleService.getSchedules();
      setSchedules(data);
    } catch (err: any) {
      setError(err.response?.data?.error || "Failed to load schedules");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchSchedules();
  }, []);

  return (
    <div className="container mt-0">
      {loading && <div className="spinner-border" role="status"></div>}
      {error && <p style={{ color: "red" }}>{error}</p>}

      {!loading && !error && (
        <>
          <button
            className="btn btn-primary btn-sm"
            onClick={() => navigate("/schedules/create")}
          >
            Create a new schedule
          </button>
          <div className="list-group">
            {schedules.map((schedule: ISchedule) => (
              <ScheduleItem
                key={schedule.id}
                {...schedule}
                refresh={fetchSchedules}
              />
            ))}
          </div>
        </>
      )}
    </div>
  );
}
