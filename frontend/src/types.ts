export interface Note {
  id: string;
  userId: string;
  title: string;
  content: string;
  createdAt: string;
  updatedAt: string;
}

export interface Paged<T> {
  items: T[];
  total: number;
}

export interface User {
  id: string;
  username: string;
  email: string;
  createdAt: string;
}