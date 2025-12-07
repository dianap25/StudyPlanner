import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { type ISchedule } from '../schedules-view/ScheduleItem';
import { ScheduleService } from '../../services/ScheduleService';
import type { AxiosError } from 'axios';
import type { ICourse } from '../courses-view/CoursesView';
import ScheduleCourseItem from './ScheduleCourseItem';
import { useSchedule } from '../../hooks/useSchedule';

export interface IScheduleCourse extends ICourse {}

export interface IScheduleDetails extends ISchedule {
  courses: IScheduleCourse[];
}

export default function ScheduleDetails() {
  const { id } = useParams();
  const { schedule, loading, error, removeCourse } = useSchedule(id);

  return (
    <div className="container p-3">
      <div className="card shadow">
        <div className="card-header text-left">
          <h2 className="mb-1">{schedule?.name ?? 'Schedule'}</h2>
          <h4 className="text-muted">Semester: {schedule?.semesterNumber ?? '-'}</h4>
          <h5 className="text-muted">
            Created: {schedule ? new Date(schedule.dateCreated).toLocaleString() : '-'}
          </h5>
        </div>

        <div className="card-body">
          {loading ? (
            <div
              className="d-flex justify-content-center align-items-center"
              style={{ minHeight: 160 }}
            >
              <div className="spinner-border" role="status">
                <span className="visually-hidden">Loading...</span>
              </div>
            </div>
          ) : error ? (
            <div className="alert alert-danger text-center mb-0">{error}</div>
          ) : (
            <>
              <div className="d-flex justify-content-center gap-2 mb-3">
                <button className="btn btn-primary">Define Course Groups</button>
                <button className="btn btn-primary">Define Requirements</button>
              </div>

              <div className="mb-4">
                <div className="d-flex gap-3 align-items-center mb-2">
                  <h4 className="text-muted">Courses</h4>
                  <Link to={`/schedules/${id}/courses`} className="btn btn-outline-primary btn-sm">
                    <i className="bi bi-plus-lg fs-4"></i>
                  </Link>
                </div>
                <div className="border shadow-sm rounded p-3">
                  {schedule?.courses.map((course) => (
                    <ScheduleCourseItem {...course} onUpdate={removeCourse} />
                  ))}
                </div>
              </div>

              <div>
                <h4 className="text-muted">Summary</h4>
                <div className="border rounded p-3">{}</div>
              </div>
            </>
          )}
        </div>
      </div>
    </div>
  );
}
