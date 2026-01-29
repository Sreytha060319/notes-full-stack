import { defineStore } from 'pinia';
import { ref } from 'vue';
import api from '../api';
import type { Note, Paged } from '../types';

export const useNotesStore = defineStore('notes', () => {
  const notes = ref<Note[]>([]);
  const total = ref(0);
  const loading = ref(false);
  const error = ref<string | null>(null);
  
  const query = ref({
    search: '',
    sort: 'createdAt_desc',
    skip: 0,
    take: 5
  });

const fetch = async () => {
  loading.value = true;
  error.value = null;
  
  try {
    const { search, sort, skip, take } = query.value;
    const res = await api.get<Paged<Note>>('/api/notes', {
      params: { 
        search: search || undefined,  // FIX THIS LINE
        sort, 
        skip, 
        take 
      }
    });
    notes.value = res.data.items;
    total.value = res.data.total;
  } catch (err: any) {
    error.value = err.message || 'Failed to fetch notes';
    console.error('Error fetching notes:', err);
  } finally {
    loading.value = false;
  }
};

 const create = async (payload: { title: string; content?: string }) => {
  loading.value = true;
  error.value = null;
  
  try {
    await api.post('/api/notes', payload);
    await fetch(); // Refresh the list
    return true; // Return success
  } catch (err: any) {
    error.value = err.message || 'Failed to create note';
    console.error('Error creating note:', err);
    throw err;
  } finally {
    loading.value = false;
  }
};
  const update = async (id: string, payload: { title: string; content?: string }) => {
    loading.value = true;
    error.value = null;
    
    try {
      await api.put(`/api/notes/${id}`, payload);
      await fetch(); // Refresh the list
    } catch (err: any) {
      error.value = err.message || 'Failed to update note';
      console.error('Error updating note:', err);
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const remove = async (id: string) => {
    loading.value = true;
    error.value = null;
    
    try {
      await api.delete(`/api/notes/${id}`);
      notes.value = notes.value.filter((n: Note) => n.id !== id);
      total.value--;
    } catch (err: any) {
      error.value = err.message || 'Failed to delete note';
      console.error('Error deleting note:', err);
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const getOne = async (id: string): Promise<Note> => {
    loading.value = true;
    error.value = null;
    
    try {
      const res = await api.get<Note>(`/api/notes/${id}`);
      return res.data;
    } catch (err: any) {
      error.value = err.message || 'Failed to fetch note';
      console.error('Error fetching note:', err);
      throw err;
    } finally {
      loading.value = false;
    }
  };

  return {
    notes,
    total,
    loading,
    error,
    query,
    fetch,
    create,
    update,
    remove,
    getOne
  };
});