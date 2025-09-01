import { defineStore } from 'pinia';
import api from '../api';
import type { Note, Paged } from '../types';

export const useNotesStore = defineStore('notes', {
  state: () => ({
    notes: [] as Note[],
    total: 0,
    loading: false,
    query: { search: '', sort: 'createdAt_desc', skip: 0, take: 10 },
    userId: 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', // demo; remove when JWT
  }),
  actions: {
    async fetch() {
      this.loading = true;
      const { search, sort, skip, take } = this.query;
      const res = await api.get<Paged<Note>>('/api/notes', {
        params: { search: search || null, sort, skip, take, userId: this.userId }
      });
      this.notes = res.data.items;
      this.total = res.data.total;
      this.loading = false;
    },
    async create(payload: { title: string; content?: string }) {
      const res = await api.post('/api/notes', { ...payload }, { params: { userId: this.userId } });
      await this.fetch(); // simple refresh (could do optimistic)
      return res.data;
    },
    async update(id: string, payload: { title: string; content?: string }) {
      await api.put(`/api/notes/${id}`, payload, { params: { userId: this.userId } });
      await this.fetch();
    },
    async remove(id: string) {
      await api.delete(`/api/notes/${id}`, { params: { userId: this.userId } });
      this.notes = this.notes.filter(n => n.id !== id);
      this.total--;
    },
    async getOne(id: string) {
      const res = await api.get<Note>(`/api/notes/${id}`, { params: { userId: this.userId } });
      return res.data;
    }
  }
});
