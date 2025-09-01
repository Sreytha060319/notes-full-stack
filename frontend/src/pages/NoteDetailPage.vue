<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { useRoute } from 'vue-router';
import { useNotesStore } from '../stores/notes';
import type { Note } from '../types';

const route = useRoute();
const store = useNotesStore();
const note = ref<Note | null>(null);

onMounted(async () => {
  note.value = await store.getOne(route.params.id as string);
});
</script>

<template>
  <div class="max-w-3xl mx-auto p-4">
    <router-link to="/notes" class="underline">&larr; Back</router-link>
    <div v-if="note" class="mt-4 space-y-2">
      <h1 class="text-2xl font-bold">{{ note.title }}</h1>
      <div class="text-sm opacity-70">
        Created: {{ new Date(note.createdAt).toLocaleString() }} ·
        Updated: {{ new Date(note.updatedAt).toLocaleString() }}
      </div>
      <pre class="whitespace-pre-wrap border rounded-2xl p-4">{{ note.content }}</pre>
    </div>
  </div>
</template>
