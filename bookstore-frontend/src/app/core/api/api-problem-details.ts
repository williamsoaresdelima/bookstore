export type ApiProblemDetails = {
  title?: string;
  detail?: string;
  status?: number;
  traceId?: string;
  type?: string;
  instance?: string;
  extensions?: {
    errors?: Record<string, string[]>;
    [key: string]: unknown;
  };
};

export function getProblemValidationErrors(
  problem: ApiProblemDetails | null | undefined
): Record<string, string[]> | null {
  const errors = problem?.extensions?.errors;
  if (!errors || typeof errors !== 'object') return null;
  return errors;
}
