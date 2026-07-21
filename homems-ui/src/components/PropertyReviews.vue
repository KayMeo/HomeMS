<script setup lang="ts">
import { ref, onMounted } from 'vue';
import api from '../services/api.ts';

const props = defineProps<{ propertyId: string }>();

const reviews = ref<any[]>([]);
const rating = ref(5);
const hoverRating = ref(0);
const comment = ref('');
const errorMessage = ref('');
const successMessage = ref('');
const isLoading = ref(false);

const fetchReviews = async () => {
  try {
    const response = await api.get(`/api/reviews/property/${props.propertyId}`);
    reviews.value = response.data;
  } catch (err) {
    console.warn("Failed to load reviews.");
  }
};

const submitReview = async () => {
  if (!comment.value.trim()) return;
  isLoading.value = true;
  errorMessage.value = '';
  successMessage.value = '';

  try {
    await api.post('/api/reviews', {
      propertyId: props.propertyId,
      rating: rating.value,
      comment: comment.value,
    });
    successMessage.value = 'Review verified and published!';
    comment.value = '';
    rating.value = 5;
    await fetchReviews(); // Reload review list
  } catch (err: any) {
    errorMessage.value = err.response?.data || 'Failed to submit review.';
  } finally {
    isLoading.value = false;
  }
};

onMounted(() => {
  fetchReviews();
});
</script>

<template>
  <div class="reviews-section">
    <h3>💬 Resident Feedback & Reviews</h3>

    <!-- List of Existing Reviews -->
    <div class="reviews-list">
      <div v-if="reviews.length === 0" class="no-reviews">
        No verified tenant reviews found for this property yet. Be the first to leave feedback!
      </div>
      <div v-for="rev in reviews" :key="rev.id" class="review-card">
        <div class="review-meta">
            <div>
                <strong>{{ rev.tenant?.name || 'Verified Resident' }}</strong>
                <span v-if="rev.roomNumber" class="room-tag">Room #{{ rev.roomNumber }}</span>
            </div>
          <span class="stars">
            ★ <span class="rating-num">{{ rev.rating }}/5</span>
          </span>
        </div>
        <p class="comment">{{ rev.comment }}</p>
        <span class="date">{{ new Date(rev.createdAt).toLocaleDateString() }}</span>
      </div>
    </div>

    <!-- Submit Review Form -->
    <div class="review-form">
      <h4>Submit Verified Review</h4>
      <p class="verification-note">⚠️ Submission requires an active or historical lease on this property.</p>

      <!-- Star Input Element -->
      <div class="star-rating">
        <span 
          v-for="star in 5" 
          :key="star"
          class="star"
          :class="{ active: star <= (hoverRating || rating) }"
          @mouseover="hoverRating = star"
          @mouseleave="hoverRating = 0"
          @click="rating = star"
        >
          ★
        </span>
      </div>

      <textarea 
        v-model="comment" 
        rows="3" 
        placeholder="Write about your living experience, facilities, utilities, landlord responsiveness..." 
        required
      ></textarea>

      <p v-if="errorMessage" class="error-box">{{ errorMessage }}</p>
      <p v-if="successMessage" class="success-box">{{ successMessage }}</p>

      <button @click="submitReview" :disabled="isLoading" class="btn-submit">
        {{ isLoading ? 'Verifying Lease...' : 'Submit Feedback' }}
      </button>
    </div>
  </div>
</template>

<style scoped>
.reviews-section { background: white; padding: 1.5rem; border-radius: 8px; border: 1px solid #e2e8f0; margin-top: 2rem; font-family: sans-serif; }
h3 { margin-top: 0; color: #1e293b; border-bottom: 1px solid #f1f5f9; padding-bottom: 0.5rem; }

.reviews-list { margin-bottom: 2rem; max-height: 350px; overflow-y: auto; }
.no-reviews { color: #64748b; font-style: italic; font-size: 0.9rem; }
.review-card { padding: 1rem; border-bottom: 1px solid #f1f5f9; }
.review-meta { display: flex; justify-content: space-between; align-items: center; font-size: 0.9rem; }
.stars { color: #f59e0b; font-weight: bold; }
.rating-num { color: #475569; font-size: 0.8rem; }
.comment { margin: 0.5rem 0; font-size: 0.9rem; color: #334155; line-height: 1.4; }
.date { font-size: 0.75rem; color: #94a3b8; }

.review-form { background: #f8fafc; padding: 1.25rem; border-radius: 6px; border: 1px solid #cbd5e1; }
.review-form h4 { margin: 0 0 0.25rem 0; color: #1e293b; }
.verification-note { margin: 0 0 1rem 0; font-size: 0.75rem; color: #ef4444; font-weight: 500; }

.room-tag { background: #f1f5f9; color: #475569; font-size: 0.75rem; font-weight: 600; padding: 0.15rem 0.4rem; border-radius: 4px; margin-left: 0.5rem; border: 1px solid #cbd5e1; }
.star-rating { display: flex; gap: 0.25rem; margin-bottom: 1rem; }
.star { font-size: 1.75rem; color: #cbd5e1; cursor: pointer; transition: color 0.15s; }
.star.active { color: #f59e0b; }

textarea { width: 100%; padding: 0.75rem; border: 1px solid #cbd5e1; border-radius: 4px; font-size: 0.9rem; resize: vertical; margin-bottom: 1rem; box-sizing: border-box; }
.btn-submit { background: #10b981; color: white; border: none; padding: 0.6rem 1.2rem; border-radius: 4px; font-weight: bold; cursor: pointer; }
.error-box { color: #ef4444; font-size: 0.85rem; font-weight: bold; margin-bottom: 1rem; }
.success-box { color: #10b981; font-size: 0.85rem; font-weight: bold; margin-bottom: 1rem; }
</style>