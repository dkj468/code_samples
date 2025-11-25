export interface ServerError {
  message: string;
  statusCode: number;
  detail?: string;
}
