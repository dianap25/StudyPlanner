import * as yup from "yup";
import { useForm } from "react-hook-form";
import { yupResolver } from "@hookform/resolvers/yup";
import { ScheduleService } from "../../services/ScheduleService";
import { useNavigate } from "react-router-dom";

export interface ScheduleInput {
  name: string;
  semesterNumber: number;
}

export default function NewScheduleForm() {
  const navigate = useNavigate();

  const schema = yup.object().shape({
    name: yup.string().required(),
    semesterNumber: yup.number().required(),
  });

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<ScheduleInput>({
    resolver: yupResolver(schema),
  });

  const handleCreateSchedule = async (data: ScheduleInput) => {
    await ScheduleService.createSchedule(data);
    navigate("/schedules");
  };

  return (
    <div className="container mt-0">
      <form onSubmit={handleSubmit(handleCreateSchedule)}>
        <div className="form-group">
          <label>Name</label>
          <input
            className="form-control"
            type="text"
            {...register("name")}
          ></input>
          <p className="text-danger">{errors.name?.message}</p>
        </div>

        <div className="form-group">
          <label>Semester number</label>
          <input
            className="form-control"
            type="number"
            {...register("semesterNumber")}
            min="1"
            max="10"
          ></input>
          <p className="text-danger">{errors.semesterNumber?.message}</p>
        </div>

        <button type="submit" className="btn btn-primary">
          Create a new schedule
        </button>
      </form>
    </div>
  );
}
