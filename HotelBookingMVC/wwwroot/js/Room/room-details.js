let selectedRating = 0;

function getRoomIdFromUrl() {
    const urlParams = new URLSearchParams(window.location.search);
    return urlParams.get('id');
}

async function loadRoomDetails() {
    const roomId = getRoomIdFromUrl();

    if (!roomId) {
        showError('Room ID not provided');
        return;
    }

    try {
        const response = await fetch(`/Room/GetRoomDetails?id=${roomId}`);

        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        const room = await response.json();
        displayRoomDetails(room);
        await loadReviews(roomId);

    } catch (error) {
        console.error('Error loading room details:', error);
        showError('Failed to load room details. Please try again.');
    } finally {
        hideLoading();
    }
}

async function loadReviews(roomId) {
    try {
        const response = await fetch(`/Review/GetReviewsByRoom?roomId=${roomId}`);

        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        const data = await response.json();
        displayReviews(data.reviews);

    } catch (error) {
        console.error('Error loading reviews:', error);
        document.getElementById('reviewsContainer').innerHTML =
            '<div class="error-message">Failed to load reviews</div>';
    }
}

function displayRoomDetails(room) {
    document.getElementById('roomNumber').textContent = room.roomNumber || '-';
    document.getElementById('roomId').textContent = `Room ID: ${room.roomId || '-'}`;
    document.getElementById('capacity').textContent = `${room.capacity || 0} guests`;
    document.getElementById('roomType').textContent = room.roomTypeName || room.roomType || 'Not specified';
    document.getElementById('price').textContent = `$${(room.pricePerNight || 0).toFixed(2)}`;

    const availabilityEl = document.getElementById('availability');
    const isAvailable = room.isAvailable;
    availabilityEl.innerHTML = `<span class="availability-badge ${isAvailable ? 'available' : 'unavailable'}">${isAvailable ? 'Available' : 'Not Available'}</span>`;

    const rating = room.averageRating || 0;
    updateRatingDisplay(rating, room.totalReviews || 0);

    document.getElementById('description').textContent = room.description || 'No description available';
    document.getElementById('roomDetailsContainer').style.display = 'block';
}

function updateRatingDisplay(rating, totalReviews) {
    const ratingStars = document.getElementById('ratingStars');
    ratingStars.textContent = '★'.repeat(Math.floor(rating)) + '☆'.repeat(5 - Math.floor(rating));
    document.getElementById('rating').textContent = `${rating.toFixed(1)}/5.0`;
    document.getElementById('totalReviews').textContent = `${totalReviews} reviews`;
}

function displayReviews(reviews) {
    const container = document.getElementById('reviewsContainer');

    if (!reviews || reviews.length === 0) {
        container.innerHTML = '<div class="no-reviews">No reviews yet. Be the first to review this room!</div>';
        return;
    }

    const reviewsHtml = reviews.map(review => `
        <div class="review-item">
            <div class="review-header">
                <div class="review-user-info">
                    <div class="review-username">${review.userName || review.userEmail || 'Anonymous'}
                        <span class="stars">${'★'.repeat(review.rating)}${'☆'.repeat(5 - review.rating)}</span>
                        <span class="review-rating-text">${review.rating}/5</span>
                    </div>
                </div>
                <div class="review-actions">
                    <button class="btn btn-danger btn-small" onclick="deleteReview('${review.reviewId || review.id || review.ReviewId}')">
                        Delete
                    </button>
                </div>
            </div>
            <div class="review-content">${review.content || 'No comment provided.'}</div>
        </div>
    `).join('');

    container.innerHTML = reviewsHtml;
}

function openReviewModal() {
    const roomId = getRoomIdFromUrl();
    if (!roomId) return;

    document.getElementById('reviewRoomId').value = roomId;
    document.getElementById('reviewModal').style.display = 'block';
    resetReviewForm();
}

function closeReviewModal() {
    document.getElementById('reviewModal').style.display = 'none';
    resetReviewForm();
}

function resetReviewForm() {
    document.getElementById('reviewForm').reset();
    document.getElementById('reviewAlert').innerHTML = '';
    selectedRating = 0;
    updateRatingStars();
}

function highlightStars(rating) {
    const stars = document.querySelectorAll('.rating-star');
    stars.forEach((star, index) => {
        if (index < rating) {
            star.classList.add('active');
        } else {
            star.classList.remove('active');
        }
    });

    const ratingTexts = ['', 'Poor', 'Fair', 'Good', 'Very Good', 'Excellent'];
    document.getElementById('ratingText').textContent = `(${ratingTexts[rating] || 'Select rating'})`;
}

function updateRatingStars() {
    highlightStars(selectedRating);
}

// Thêm function để lấy cookie
function getCookie(name) {
    const value = `; ${document.cookie}`;
    const parts = value.split(`; ${name}=`);
    if (parts.length === 2) return parts.pop().split(';').shift();
    return null;
}

async function submitReview() {
    const form = document.getElementById('reviewForm');
    const formData = new FormData(form);

    if (!selectedRating) {
        showReviewAlert('Please select a rating', 'danger');
        return;
    }

    if (!formData.get('content').trim()) {
        showReviewAlert('Please write a review', 'danger');
        return;
    }

    const reviewData = {
        roomId: formData.get('roomId'),
        rating: selectedRating,
        content: formData.get('content').trim()
    };

    // Lấy token từ cookie
    const token = getCookie('HotelBookingAuthToken');

    const headers = {
        'Content-Type': 'application/json',
    };

    // Thêm Authorization header nếu có token
    if (token) {
        headers['Authorization'] = `Bearer ${token}`;
    }

    try {
        const token = getCookie('HotelBookingAuthToken');

        const response = await fetch('https://localhost:7019/api/Review/Create', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            credentials: 'include',
            body: JSON.stringify(reviewData)
        });


        const result = await response.json();

        if (result.success) {
            showReviewAlert('Review submitted successfully!', 'success');
            setTimeout(() => {
                closeReviewModal();
                loadReviews(getRoomIdFromUrl());
            }, 1500);
        } else {
            showReviewAlert(result.message || 'Failed to submit review', 'danger');
        }

    } catch (error) {
        console.error('Error submitting review:', error);
        showReviewAlert('Failed to submit review. Please try again.', 'danger');
    }
}

async function deleteReview(reviewId) {
    console.log('Review ID:', reviewId);
    if (!reviewId) {
        alert('Invalid review ID');
        return;
    }

    if (!confirm('Are you sure you want to delete this review?')) {
        return;
    }

    // Lấy token từ cookie
    const token = getCookie('HotelBookingAuthToken');

    const headers = {
        'Content-Type': 'application/json',
    };

    // Thêm Authorization header nếu có token
    if (token) {
        headers['Authorization'] = `Bearer ${token}`;
    }

    try {
        const response = await fetch('/Review/DeleteReview', {
            method: 'POST',
            headers: headers,
            credentials: 'include', // Quan trọng: gửi cookies
            body: JSON.stringify({ reviewId: reviewId })
        });

        const result = await response.json();

        if (result.success) {
            loadReviews(getRoomIdFromUrl());
        } else {
            alert(result.message || 'Failed to delete review');
        }

    } catch (error) {
        console.error('Error deleting review:', error);
        alert('Failed to delete review. Please try again.');
    }
}
function showReviewAlert(message, type) {
    const alert = document.getElementById('reviewAlert');
    alert.innerHTML = `<div class="alert alert-${type}">${message}</div>`;
}

function showError(message) {
    const errorDiv = document.getElementById('errorMessage');
    errorDiv.innerHTML = `<div class="error-message">${message}</div>`;
}

function hideLoading() {
    document.getElementById('loading').style.display = 'none';
}

function editRoom() {
    const roomId = getRoomIdFromUrl();
    if (roomId) {
        window.location.href = `/Room/Edit/${roomId}`;
    }
}

// Event Listeners
document.addEventListener('DOMContentLoaded', function () {
    const stars = document.querySelectorAll('.rating-star');

    stars.forEach(star => {
        star.addEventListener('click', function () {
            selectedRating = parseInt(this.dataset.rating);
            document.getElementById('reviewRating').value = selectedRating;
            updateRatingStars();
        });

        star.addEventListener('mouseover', function () {
            const hoverRating = parseInt(this.dataset.rating);
            highlightStars(hoverRating);
        });
    });

    document.querySelector('.rating-input').addEventListener('mouseleave', function () {
        updateRatingStars();
    });

    loadRoomDetails();
});

window.onclick = function (event) {
    const modal = document.getElementById('reviewModal');
    if (event.target === modal) {
        closeReviewModal();
    }
}