export interface ChatComment {
  id: number;
  body: string;
  activityId: string;
  username: string;
  displayName: string;
  image: string;
  createdAt: Date;
}
