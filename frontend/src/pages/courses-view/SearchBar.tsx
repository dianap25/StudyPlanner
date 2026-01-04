import * as yup from "yup";
import { useEffect } from "react";
import { useForm } from "react-hook-form";
import { yupResolver } from "@hookform/resolvers/yup";
import { defaultFilter, type SearchFilters } from "./SearchUtils";

interface SearchBarProps {
  scheduleId?: number;
  onSearch: (filters: SearchFilters) => void;
}

type FormValues = Partial<SearchFilters>;

const schema: yup.ObjectSchema<FormValues> = yup.object().shape({
  scheduleId: yup.number().optional(),
  courseName: yup.string().optional(),
  faculty: yup.string().optional(),
  term: yup.string().optional(),
  ects: yup
    .number()
    .transform((v, ov) => (ov === "" ? undefined : v))
    .min(0)
    .optional(),
});

export default function SearchBar({ scheduleId, onSearch }: SearchBarProps) {
  const {
    register,
    handleSubmit,
    reset,
    setValue,
    formState: { errors },
  } = useForm<FormValues>({
    resolver: yupResolver(schema),
    defaultValues: defaultFilter,
  });

  useEffect(() => {
    if (scheduleId !== undefined) {
      setValue("scheduleId", scheduleId, { shouldValidate: false, shouldDirty: false });
    } else {
      setValue("scheduleId", undefined, { shouldValidate: false, shouldDirty: false });
    }
  }, [scheduleId, setValue]);

  const handleSearch = (data: FormValues) => {
    const normalized: SearchFilters = {
      scheduleId: data.scheduleId,
      courseName: data.courseName?.trim() || undefined,
      faculty: data.faculty?.trim() || undefined,
      term: data.term || undefined,
      ects: data.ects ?? undefined,
    };
    onSearch(normalized);
  };

  const handleResetAndSearch = () => {
    reset({ ...defaultFilter, scheduleId });

    onSearch({
      scheduleId,
      courseName: undefined,
      faculty: undefined,
      term: undefined,
      ects: undefined,
    });
  };

  return (
    <div className="card shadow mb-5 mx-5">
      <div className="card-body">
        <form onSubmit={handleSubmit(handleSearch)}>
          <input type="hidden" {...register("scheduleId")} />

          <div className="row g-3 mb-3">
            <div className="col-md-6">
              <label className="form-label">Course (client-side)</label>
              <input
                type="text"
                className="form-control"
                placeholder="Search by course name"
                {...register("courseName")}
              />
              {errors.courseName && (
                <div className="invalid-feedback d-block">{String(errors.courseName.message)}</div>
              )}
            </div>

            <div className="col-md-2">
              <label className="form-label">FacultyId</label>
              <input
                type="text"
                className="form-control"
                placeholder=""
                {...register("faculty")}
              />
              {errors.faculty && (
                <div className="invalid-feedback d-block">{String(errors.faculty.message)}</div>
              )}
            </div>

            <div className="col-md-2">
              <label className="form-label">Term</label>
              <select className="form-select" {...register("term")}>
                <option value="">All Terms</option>
                <option value="Winter">Winter</option>
                <option value="Summer">Summer</option>
                <option value="All Year">All Year</option>
              </select>
              {errors.term && (
                <div className="invalid-feedback d-block">{String(errors.term.message)}</div>
              )}
            </div>

            <div className="col-md-2">
              <label className="form-label">ECTS</label>
              <input type="number" className="form-control" min={0} {...register("ects")} />
              {errors.ects && (
                <div className="invalid-feedback d-block">{String(errors.ects.message)}</div>
              )}
            </div>
          </div>

          <div className="row">
            <div className="col d-flex align-items-center">
              <button
                type="button"
                onClick={() => window.history.back()}
                className="btn btn-outline-primary"
              >
                Back
              </button>
            </div>
            <div className="col d-flex justify-content-end gap-2">
              <button type="button" className="btn btn-outline-secondary" onClick={() => handleResetAndSearch()}>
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
