<script setup lang="ts">
import { onMounted, ref, computed } from 'vue';
import { useNotesStore } from '../stores/notes';

const store = useNotesStore();
const newTitle = ref('');
const newContent = ref('');
const editingId = ref<string|null>(null);
const editTitle = ref(''); 
const editContent = ref('');

const canCreate = computed(() => newTitle.value.trim().length > 0);

onMounted(store.fetch);

// DEBOUNCE FOR SEARCH
let searchTimeout: number;

function handleSearch() {
  clearTimeout(searchTimeout);
  searchTimeout = window.setTimeout(() => {
    store.query.skip = 0;
    store.fetch();
  }, 500);
}

function handleSort() {
  store.query.skip = 0;
  store.fetch();
}

async function createNote() {
  if (!canCreate.value) return;
  
  try {
    await store.create({ 
      title: newTitle.value.trim(), 
      content: newContent.value 
    });
    
    // CLEAR FORM AFTER SUCCESS
    newTitle.value = '';
    newContent.value = '';
    
  } catch (error) {
    console.error('Failed to create note:', error);
  }
}

function startEdit(id: string) {
  const n = store.notes.find(x => x.id === id)!;
  editingId.value = id;
  editTitle.value = n.title;
  editContent.value = n.content ?? '';
}

async function saveEdit() {
  if (!editingId.value) return;
  await store.update(editingId.value, { 
    title: editTitle.value.trim(), 
    content: editContent.value 
  });
  editingId.value = null;
}
</script>

<template>
  <div class="max-w-3xl mx-auto p-4 space-y-4">
    <h1 class="text-2xl font-bold">Notes by Chantha</h1>

    <!-- Search / Sort -->
    <div class="flex flex-col md:flex-row gap-2">
      <input 
        v-model="store.query.search" 
        @input="handleSearch"
        placeholder="Search..."
        class="border rounded-xl px-3 py-2 w-full" 
      />
      <select 
        v-model="store.query.sort" 
        @change="handleSort"
        class="border rounded-xl px-3 py-2"
      >
        <option value="createdAt_desc">Newest</option>
        <option value="createdAt_asc">Oldest</option>
        <option value="title_asc">Title A→Z</option>
        <option value="title_desc">Title Z→A</option>
      </select>
    </div>

    <!-- Create -->
    <div class="border rounded-2xl p-4 space-y-2">
      <input 
        v-model="newTitle" 
        placeholder="Title *" 
        class="border rounded-xl px-3 py-2 w-full" 
      />
      <textarea 
        v-model="newContent" 
        placeholder="Content (optional)" 
        class="border rounded-xl px-3 py-2 w-full"
      ></textarea>
      <button 
        :disabled="!canCreate" 
        @click="createNote"
        class="px-4 py-2 rounded-2xl bg-black text-white disabled:opacity-50"
      >
        Create
      </button>
    </div>

    <!-- List -->
    <div v-if="store.loading">Loading…</div>
    <ul v-else class="space-y-2">
      <li 
        v-for="n in store.notes" 
        :key="n.id" 
        class="border rounded-2xl p-4"
      >
        <div class="flex items-center justify-between gap-2">
          <router-link 
            :to="`/notes/${n.id}`" 
            class="font-semibold hover:underline"
          >
            {{ n.title }}
          </router-link>
          <div class="text-sm opacity-70">
            Created {{ new Date(n.createdAt).toLocaleString() }}
          </div>
        </div>

        <div v-if="editingId !== n.id" class="mt-2 flex gap-2">
          <button 
            @click="startEdit(n.id)" 
            class="px-3 py-1 rounded-xl border"
          >
            Edit
          </button>
          <button 
            @click="store.remove(n.id)" 
            class="px-3 py-1 rounded-xl border"
          >
            Delete
          </button>
        </div>

        <div v-else class="mt-3 space-y-2">
          <input 
            v-model="editTitle" 
            class="border rounded-xl px-3 py-2 w-full" 
          />
          <textarea 
            v-model="editContent" 
            class="border rounded-xl px-3 py-2 w-full"
          ></textarea>
          <div class="flex gap-2">
            <button 
              @click="saveEdit" 
              class="px-3 py-1 rounded-xl bg-black text-white"
            >
              Save
            </button>
            <button 
              @click="editingId=null" 
              class="px-3 py-1 rounded-xl border"
            >
              Cancel
            </button>
          </div>
        </div>
      </li>
    </ul>

    <!-- Simple pagination -->
    <div class="flex items-center gap-4">
      <button 
        class="border rounded-xl px-4 py-2 disabled:opacity-50"
        :disabled="store.query.skip === 0"
        @click="store.query.skip = Math.max(0, store.query.skip - store.query.take); store.fetch()"
      >
        ← Prev
      </button>
      
      <div class="text-sm">
        Page {{ Math.floor(store.query.skip / store.query.take) + 1 }} 
        of {{ Math.ceil(store.total / store.query.take) }}
        <span class="opacity-70 ml-2">
          ({{ store.notes.length }} of {{ store.total }} notes)
        </span>
      </div>
      
      <button 
        class="border rounded-xl px-4 py-2 disabled:opacity-50"
        :disabled="store.query.skip + store.query.take >= store.total"
        @click="store.query.skip += store.query.take; store.fetch()"
      >
        Next →
      </button>
    </div>
  </div>
</template>