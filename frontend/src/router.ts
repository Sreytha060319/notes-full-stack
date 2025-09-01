import { createRouter, createWebHistory } from 'vue-router';
// import NotesPage from './pages/NotesPage.vue';
// import NoteDetailPage from './pages/NoteDetailPage.vue';

import NoteDetailPage from '../src/pages/NoteDetailPage.vue';
import NotesPage from '../src/pages/NotesPage.vue';

export default createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', redirect: '/notes' },
    { path: '/notes', component: NotesPage },
    { path: '/notes/:id', component: NoteDetailPage, props: true },
  ]
});
