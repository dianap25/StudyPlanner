import * as yup from 'yup';
import { useForm } from 'react-hook-form';
import { yupResolver } from '@hookform/resolvers/yup';
import { defaultFilter, type SearchFilters } from './SearchUtils';

interface SearchBarProps {
  onSearch: (filters: SearchFilters) => void;
}

export default function SearchBar(props: SearchBarProps) {
  const schema = yup.object().shape({
    courseName: yup.string().notRequired(),
    faculty: yup.string().notRequired(),
    term: yup.string().notRequired(),
    ects: yup
      .number()
      .notRequired()
      .transform((value, originalValue) => (originalValue === '' ? undefined : value)),
  }) as yup.ObjectSchema<SearchFilters>;

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<SearchFilters>({
    resolver: yupResolver(schema),
    defaultValues: defaultFilter,
  });

  const handleSearch = (data: SearchFilters) => {
    props.onSearch(data);
  };

  const handleReset = () => {
    reset();
  };

  return (
    <div className="card shadow mb-5 mx-5">
      <div className="card-body">
        <form onSubmit={handleSubmit(handleSearch)}>
          <div className="row g-3 mb-3">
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
              <label className="form-label">min ECTS</label>
              <input
                type="number"
                className="form-control"
                placeholder="ECTS"
                min={0}
                {...register('ects')}
              />
              {errors.ects && <div className="invalid-feedback d-block">{errors.ects.message}</div>}
            </div>
          </div>

          <div className="row">
            <div className="col d-flex align-items-center">
              <button onClick={() => window.history.back()} className="btn btn-outline-primary">
                Back
              </button>
            </div>
            <div className="col d-flex justify-content-end gap-2">
              <button type="button" className="btn btn-outline-secondary" onClick={handleReset}>
                Reset
              </button>
              <button type="submit" className="btn btn-primary">
                Search
              </button>
            </div>
          </div>
        </form>
      </div>
    </div>
  );
}
