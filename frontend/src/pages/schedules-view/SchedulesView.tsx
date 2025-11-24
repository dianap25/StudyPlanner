import { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import type { ISchedule } from "./ScheduleItem";
import { ScheduleService } from "../../services/ScheduleService";
import ScheduleItem from "./ScheduleItem";
<<<<<<< HEAD
import type { AxiosError } from "axios";
=======
import FilterDropdown from "./FilterDropdown";
>>>>>>> ce37c31 (implemented filtering by semester, and sorting by date)

export default function SchedulesView() {
  const [schedules, setSchedules] = useState<ISchedule[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [filter, setFilter] = useState<string>("All");
  const [orderAsc, setOrderAsc] = useState<boolean>(true);
  const navigate = useNavigate();

  const fetchSchedules = async () => {
    setLoading(true);
    setError("");

    try {
      const data = await ScheduleService.getSchedules();
      setSchedules(data);
    } catch (err: unknown) {

      if (typeof err === "object" && err !== null && "response" in err) {
        const axiosErr = err as AxiosError<{ error?: string }>;
        setError(
          axiosErr.response?.data?.error || axiosErr.message || "Failed to load schedules"
        );
      } else if (err instanceof Error) {
        setError(err.message);
      } else {
        setError("Failed to load schedules");
      }
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchSchedules();
  }, []);

  const availableSemesters = useMemo(() => {
    const semesters = schedules.map((s) => s.semesterNumber.toString());
    const semesterArray = Array.from(new Set(semesters)).sort(
      (a, b) => Number(a) - Number(b)
    );
    return ["All", ...semesterArray];
  }, [schedules]);

  const filteredSchedules = useMemo(() => {
    let filtered = schedules;

    if (filter !== "All") {
      filtered = schedules.filter((s) => s.semesterNumber === Number(filter));
    }

    filtered = filtered
      .slice()
      .sort((a, b) =>
        orderAsc
          ? a.dateCreated.localeCompare(b.dateCreated)
          : b.dateCreated.localeCompare(a.dateCreated)
      );

    return filtered;
  }, [schedules, filter, orderAsc]);

  return (
    <div className="container p-3">
      {loading && <div className="spinner-border" role="status"></div>}
      {error && <p className="text-danger">{error}</p>}

      {!loading && !error && (
        <>
          <div className="d-flex justify-content-between">
            <button
              className="btn btn-primary btn-sm m-3"
              onClick={() => navigate("/schedules/create")}
            >
              Create a new schedule
            </button>

            <FilterDropdown
              filter={filter}
              orderAsc={orderAsc}
              setFilter={setFilter}
              setOrderAsc={setOrderAsc}
              availableSemesters={availableSemesters}
            />
          </div>

          <div className="list-group">
            {filteredSchedules.map((schedule: ISchedule) => (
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
