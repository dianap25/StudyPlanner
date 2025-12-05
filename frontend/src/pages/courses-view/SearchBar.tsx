import * as yup from 'yup';
import { useForm } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';

interface SearchFilters {
  courseName?: string;
  faculty?: string;
  term?: string;
  ects?: string;
}

interface SearchBarProps {
  onSearch?: (filters: SearchFilters) => void;
}

export default function SearchBar(props: SearchBarProps) {
  const schema = yup.object().shape({
    courseName: yup.string().notRequired(),
    faculty: yup.string().notRequired(),
    term: yup.string().notRequired(),
    ects: yup.string().notRequired(),
  }) as yup.ObjectSchema<SearchFilters>;

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<SearchFilters>({
    resolver: yupResolver(schema),
    defaultValues: {
      courseName: '',
      faculty: '',
      term: '',
      ects: '',
    },
  });

  const handleSearch = (data: SearchFilters) => {
    if (props.onSearch) {
      props.onSearch(data);
    }
  };

  const handleReset = () => {
    reset();
  };

  return (
    <div className="card shadow mb-5 mx-5">
      <div className="card-body">
        <form onSubmit={handleSubmit(handleSearch)}>
          <div className="row g-3">
            <div className="col-md-7">
              <label className="form-label">Course</label>
              <input
                type="text"
                className="form-control"
                placeholder="Search by course name"
                {...register('courseName')}
              />
              {errors.courseName && (
                <div className="invalid-feedback d-block">{errors.courseName.message}</div>
              )}
            </div>

            <div className="col-md-2">
              <label className="form-label">Faculty</label>
              <input
                type="text"
                className="form-control"
                placeholder="Search by faculty"
                {...register('faculty')}
              />
              {errors.faculty && (
                <div className="invalid-feedback d-block">{errors.faculty.message}</div>
              )}
            </div>

            <div className="col-md-2">
              <label className="form-label">Term</label>
              <select className="form-select" {...register('term')}>
                <option value="">All Terms</option>
                <option value="Winter">Winter</option>
                <option value="Summer">Summer</option>
                <option value="All Year">All Year</option>
              </select>
              {errors.term && <div className="invalid-feedback d-block">{errors.term.message}</div>}
            </div>

            <div className="col-md-1">
              <label className="form-label">ECTS</label>
              <input
                type="number"
                className="form-control"
                placeholder="ECTS"
                {...register('ects')}
              />
              {errors.ects && <div className="invalid-feedback d-block">{errors.ects.message}</div>}
            </div>

            <div className="col-md-2 d-flex align-items-end gap-2">
              <button type="submit" className="btn btn-primary w-100">
                Search
              </button>
              <button
                type="button"
                className="btn btn-outline-secondary w-100"
                onClick={handleReset}
              >
                Reset
              </button>
            </div>
          </div>
        </form>
      </div>
    </div>
  );
}
