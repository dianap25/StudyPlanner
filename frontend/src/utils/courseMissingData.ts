export type MissingCourseLike = {
  terms?: string[] | null;
  ects?: number | null;
};

export function getMissingDataReasons(course: MissingCourseLike): string[] {
  const reasons: string[] = [];

  const terms = Array.isArray(course.terms) ? course.terms : [];
  const ects =
  typeof course.ects === "number" && Number.isFinite(course.ects) ? course.ects : NaN;

  if (terms.length === 0) reasons.push("Missing terms");
  if (!Number.isFinite(ects) || ects <= 0) reasons.push("Missing/invalid ECTS");

  return reasons;
}
