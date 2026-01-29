<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { useNotesStore } from '../stores/notes';

const route = useRoute();
const router = useRouter();
const store = useNotesStore();
const note = ref<any>(null);
const loading = ref(true);

onMounted(async () => {
  const noteId = route.params.id as string;
  try {
    const data = await store.getOne(noteId);
    note.value = data;
  } catch (error) {
    console.error('Error loading note:', error);
  } finally {
    loading.value = false;
  }
});

function goBack() {
  router.push('/notes');
}
</script>

<template>
  <div class="max-w-3xl mx-auto p-4">
    <button 
      @click="goBack"
      class="mb-4 px-4 py-2 rounded-xl border hover:bg-gray-50"
    >
      ← Back to Notes
    </button>

    <div v-if="loading" class="text-center py-8">
      Loading note...
    </div>

    <div v-else-if="note" class="border rounded-2xl p-6 space-y-4">
      <div class="flex items-start justify-between">
        <h1 class="text-2xl font-bold">{{ note.title }}</h1>
        <div class="text-sm text-gray-500">
          {{ new Date(note.createdAt).toLocaleString() }}
        </div>
      </div>

      <div v-if="note.updatedAt && note.updatedAt !== note.createdAt" class="text-sm text-gray-500">
        Updated: {{ new Date(note.updatedAt).toLocaleString() }}
      </div>

      <div class="prose max-w-none">
        <div 
          class="whitespace-pre-wrap bg-gray-50 rounded-xl p-4 min-h-[200px]"
          v-html="note.content ? note.content.replace(/\n/g, '<br>') : ''"
        ></div>
      </div>

      <div class="flex gap-2 pt-4">
        <button 
          @click="router.push(`/notes/edit/${note.id}`)" 
          class="px-4 py-2 rounded-xl border hover:bg-gray-50"
        >
          Edit
        </button>
        <button 
          @click="store.remove(note.id); router.push('/notes')"
          class="px-4 py-2 rounded-xl border hover:bg-red-50 hover:text-red-600"
        >
          Delete
        </button>
      </div>
    </div>

    <div v-else class="text-center py-8">
      Note not found
    </div>
  </div>
</template>