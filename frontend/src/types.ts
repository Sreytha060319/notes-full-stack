export interface Note {
  id: string;
  userId: string;
  title: string;
  content?: string | null;
  createdAt: string;
  updatedAt: string;
}

export interface Paged<T> { items: T[]; total: number; }
