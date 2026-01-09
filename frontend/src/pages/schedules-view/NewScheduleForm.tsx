import * as yup from 'yup';
import { useForm } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import { ScheduleService } from '../../services/ScheduleService';
import { useNavigate } from 'react-router-dom';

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
    navigate('/schedules');
  };

  return (
    <div className="container p-3">
      <div className="card shadow-sm">
        <div className="card-header d-flex justify-content-between align-items-center">
          <h4 className="mb-0">Create Schedule</h4>
        </div>

        <div className="card-body">
          <form onSubmit={handleSubmit(handleCreateSchedule)}>
            <div className="form-group mb-3">
              <label>Name</label>
              <input className="form-control" type="text" {...register('name')} />
              <p className="text-danger">{errors.name?.message}</p>
            </div>

            <div className="form-group mb-3">
              <label>Semester number</label>
              <input
                className="form-control"
                type="number"
                {...register('semesterNumber')}
                min="1"
                max="10"
              />
              <p className="text-danger">{errors.semesterNumber?.message}</p>
            </div>

            <button type="submit" className="btn btn-primary mt-2">
              Create a new schedule
            </button>
          </form>
        </div>
      </div>
    </div>
  );
}
