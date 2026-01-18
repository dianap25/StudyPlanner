export interface IProgrammeClassSummaryDto {
  programmeClassId: number;
  programmeClassName: string;
  requiredEcts: number;
  sumEcts: number;
  isRequirementMet: boolean;
}

interface Props {
  summaries: IProgrammeClassSummaryDto[];
  loading?: boolean;
}

export default function SummaryTable({ summaries, loading }: Props) {
  return <div></div>;
}
