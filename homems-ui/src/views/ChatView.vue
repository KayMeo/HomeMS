<script setup lang="ts">
import { ref, onMounted, watch } from 'vue';
import { useAuthStore } from '../stores/auth';
import api from '../services/api.ts';

const authStore = useAuthStore();
const contacts = ref<any[]>([]);
const selectedContact = ref<any>(null);
const messages = ref<any[]>([]);
const newMessage = ref('');
const isLoadingContacts = ref(true);
const isLoadingMessages = ref(false);

const fetchContacts = async () => {
  try {
    const res = await api.get('/api/chats/contacts');
    contacts.value = res.data;
    if (contacts.value.length > 0) {
      selectedContact.value = contacts.value[0];
    }
  } catch (err) {
    console.error('Error fetching chat contacts.');
  } finally {
    isLoadingContacts.value = false;
  }
};

const fetchHistory = async () => {
  if (!selectedContact.value) return;
  isLoadingMessages.value = true;
  try {
    const res = await api.get(`/api/chats/history/${selectedContact.value.id}`);
    messages.value = res.data;
  } catch (err) {
    console.error('Error loading chat transcripts.');
  } finally {
    isLoadingMessages.value = false;
  }
};

const sendMessage = async () => {
  if (!newMessage.value.trim() || !selectedContact.value) return;
  try {
    const res = await api.post('/api/chats/send', {
      receiverId: selectedContact.value.id,
      messageText: newMessage.value,
    });
    messages.value.push(res.data);
    newMessage.value = '';
  } catch (err) {
    console.error('Failed to dispatch message.');
  }
};

watch(selectedContact, () => {
  fetchHistory();
});

onMounted(() => {
  fetchContacts();
});
</script>

<template>
  <div class="messenger-layout">
    <aside class="contacts-bar">
      <h3>Active Chats</h3>
      <div v-if="isLoadingContacts" class="loading">Finding lease connections...</div>
      <div v-else-if="contacts.length === 0" class="empty">No linked rental contacts found.</div>
      <div v-else class="contacts-list">
        <div 
          v-for="user in contacts" 
          :key="user.id" 
          class="contact-item"
          :class="{ active: selectedContact?.id === user.id }"
          @click="selectedContact = user"
        >
          <div class="avatar">👤</div>
          <div class="info">
            <span class="name">{{ user.name }}</span>
            <span class="role">{{ user.role }}</span>
          </div>
        </div>
      </div>
    </aside>

    <main class="chat-board">
      <div v-if="selectedContact" class="active-chat-wrapper">
        <header class="chat-header">
          <h3>💬 Chatting with {{ selectedContact.name }}</h3>
          <span class="badge">{{ selectedContact.role }}</span>
        </header>

        <div class="message-feed">
          <div v-if="isLoadingMessages" class="loading-history">Reading history files...</div>
          <div 
            v-for="msg in messages" 
            :key="msg.id" 
            class="chat-bubble" 
            :class="msg.senderId === authStore.id ? 'outgoing' : 'incoming'"
          >
            <div class="bubble-text">{{ msg.messageText }}</div>
            <span class="timestamp">{{ new Date(msg.timestamp).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' }) }}</span>
          </div>
        </div>

        <form @submit.prevent="sendMessage" class="message-input-area">
          <input v-model="newMessage" type="text" placeholder="Write message..." required />
          <button type="submit">Send</button>
        </form>
      </div>

      <div v-else class="no-selection-state">
        <div class="icon">💬</div>
        <p>Select a verified contact from the left pane to start communicating.</p>
      </div>
    </main>
  </div>
</template>

<style scoped>
.messenger-layout { display: grid; grid-template-columns: 300px 1fr; height: calc(100vh - 64px); background: #f8fafc; font-family: sans-serif; }

.contacts-bar { background: white; border-right: 1px solid #e2e8f0; padding: 1rem; display: flex; flex-direction: column; }
.contacts-bar h3 { margin: 0 0 1rem 0; font-size: 1.1rem; color: #1e293b; }
.loading, .empty { text-align: center; color: #64748b; font-size: 0.85rem; margin-top: 2rem; }

.contacts-list { display: flex; flex-direction: column; gap: 0.5rem; }
.contact-item { display: flex; align-items: center; gap: 0.75rem; padding: 0.75rem; border-radius: 8px; cursor: pointer; transition: background 0.15s; }
.contact-item:hover { background: #f1f5f9; }
.contact-item.active { background: #e2e8f0; }
.avatar { font-size: 1.5rem; }
.info { display: flex; flex-direction: column; }
.name { font-weight: 600; font-size: 0.9rem; color: #1e293b; }
.role { font-size: 0.7rem; color: #64748b; font-weight: bold; text-transform: uppercase; }

.chat-board { background: #f1f5f9; display: flex; flex-direction: column; position: relative; }
.active-chat-wrapper { display: flex; flex-direction: column; height: 100%; }

.chat-header { background: white; padding: 1rem; border-bottom: 1px solid #e2e8f0; display: flex; justify-content: space-between; align-items: center; }
.chat-header h3 { margin: 0; font-size: 1rem; color: #1e293b; }
.badge { font-size: 0.7rem; background: #3b82f6; color: white; padding: 0.2rem 0.5rem; border-radius: 12px; font-weight: bold; }

.message-feed { flex-grow: 1; padding: 1.5rem; overflow-y: auto; display: flex; flex-direction: column; gap: 1rem; }
.loading-history { text-align: center; color: #64748b; font-style: italic; font-size: 0.85rem; }
.chat-bubble { max-width: 65%; padding: 0.75rem 1rem; border-radius: 12px; position: relative; font-size: 0.9rem; line-height: 1.4; display: flex; flex-direction: column; }
.chat-bubble.incoming { background: white; align-self: flex-start; border: 1px solid #e2e8f0; border-top-left-radius: 0; }
.chat-bubble.outgoing { background: #dbeafe; color: #1e40af; align-self: flex-end; border-top-right-radius: 0; }
.timestamp { font-size: 0.65rem; color: #64748b; text-align: right; margin-top: 0.25rem; }

.message-input-area { background: white; padding: 1rem; display: flex; gap: 0.75rem; border-top: 1px solid #e2e8f0; }
.message-input-area input { flex-grow: 1; padding: 0.75rem; border: 1px solid #cbd5e1; border-radius: 6px; font-size: 0.9rem; outline: none; }
.message-input-area button { background: #2563eb; color: white; border: none; padding: 0.75rem 1.5rem; border-radius: 6px; font-weight: bold; cursor: pointer; }

.no-selection-state { display: flex; flex-direction: column; justify-content: center; align-items: center; height: 100%; color: #64748b; text-align: center; }
.no-selection-state .icon { font-size: 3rem; margin-bottom: 0.5rem; }
</style>