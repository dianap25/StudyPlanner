import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { type ISchedule } from "../schedules-view/ScheduleItem";
import { ScheduleService } from "../../services/ScheduleService";

export default function ScheduleDetails() {
  const { id } = useParams();
  const [schedule, setSchedule] = useState<ISchedule | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const fetchSchedule = async () => {
    setLoading(true);
    setError("");

    try {
      const data = await ScheduleService.getScheduleById(id);
      setSchedule(data);
    } catch (err: any) {
      setError(err.response?.data?.error || "Failed to load the schedule");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchSchedule();
  }, []);

  if (loading) return <p>loading</p>;
  if (error) return <p>{error}</p>;

  return (
    <div className="container p-3">
      <div className="border rounded p-3 d-flex justify-content-between">
        <div>
          <h1>{schedule?.name}</h1>
          <h3 className="text-muted">
            Major name - {schedule?.semesterNumber} Semester
          </h3>
        </div>
        <button className="btn btn-primary">Edit</button>
      </div>

      <div className="mt-4 d-flex justify-content-center mlr-3">
        <button className="btn btn-primary">Add Course Groups</button>
        <button className="btn btn-primary">Add Requirements</button>
      </div>

      <div className="mt-4">
        <h2>Courses</h2>
        <div className="border rounded p-3"></div>
      </div>

      <div className="mt-5">
        <h2>Completion of point requirements</h2>
        <div className="border rounded p-3"></div>
      </div>
    </div>
  );
}
