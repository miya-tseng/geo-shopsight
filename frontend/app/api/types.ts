import type { FieldError, FixTask, HealthCheck, HealthCheckSummary, Session, Shop, ShopInput } from '#shared/types'

export interface ShopSightApi {
  getSession(): Promise<Session>
  signIn(ownerId: string): Promise<Session>
  signOut(): Promise<Session>
  getShop(): Promise<Shop>
  updateShop(input: ShopInput): Promise<Shop>
  resetDemoShop(): Promise<Shop>
  runHealthCheck(): Promise<HealthCheck>
  getLatestHealthCheck(): Promise<HealthCheck | null>
  listHealthChecks(): Promise<HealthCheckSummary[]>
  getFixTasks(): Promise<FixTask[]>
  setFixTaskDone(id: string, done: boolean): Promise<FixTask>
}

export class ApiError extends Error {
  constructor(
    public readonly statusCode: number,
    public readonly data: { errors?: FieldError[] } = {},
  ) {
    super(`API error ${statusCode}`)
  }
}
