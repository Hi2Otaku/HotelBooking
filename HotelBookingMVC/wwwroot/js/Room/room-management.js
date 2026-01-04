let currentPage = 1;
let currentData = null;

document.addEventListener('DOMContentLoaded', function () {
    loadRooms();
    setupEventListeners();
});

function setupEventListeners() {
    // Enter key support for search
    document.getElementById('searchTerm').addEventListener('keypress', function (e) {
        if (e.key === 'Enter') {
            loadRooms(1);
        }
    });
}

function loadRooms(page = 1) {
    currentPage = page;
    const filterBy = document.getElementById('filterBy').value;
    const searchTerm = document.getElementById('searchTerm').value;
    const sortBy = document.getElementById('sortBy').value;
    const sortOrder = document.getElementById('sortOrder').value;
    const pageSize = document.getElementById('pageSize').value;

    showLoading(true);
    hideError();

    const params = new URLSearchParams({
        page: page,
        pageSize: pageSize,
        sortBy: sortBy,
        sortOrder: sortOrder
    });

    if (filterBy) params.append('filterBy', filterBy);
    if (searchTerm) params.append('searchTerm', searchTerm);

    fetch(`/Room/GetRooms?${params.toString()}`)
        .then(response => response.json())
        .then(data => {
            showLoading(false);

            if (data.error) {
                showError(data.error);
                return;
            }

            currentData = data;
            displayRooms(data);
            displayPagination(data);
            displayResultsInfo(data);
        })
        .catch(error => {
            showLoading(false);
            showError('Error loading rooms: ' + error.message);
        });
}

function displayRooms(data) {
    const tbody = document.getElementById('roomTableBody');
    tbody.innerHTML = '';

    if (!data.rooms || data.rooms.length === 0) {
        tbody.innerHTML = '<tr><td colspan="10" style="text-align: center; padding: 40px; color: #7f8c8d;">No rooms found</td></tr>';
        return;
    }

    data.rooms.forEach(room => {
        const row = document.createElement('tr');
        row.innerHTML = `
            <td><strong>${room.roomNumber || 'N/A'}</strong></td>
            <td><small>${room.roomId || 'N/A'}</small></td>
            <td>${room.capacity || 0} people</td>
            <td><span class="room-type-badge">${room.roomTypeName || room.roomType || 'N/A'}</span></td>
            <td><strong>$${room.pricePerNight ? room.pricePerNight.toFixed(2) : '0.00'}</strong></td>
            <td style="max-width: 200px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap;">${room.description || 'No description'}</td>
            <td>
                <span class="${room.isAvailable ? 'status-available' : 'status-unavailable'}">
                    ${room.isAvailable ? 'Available' : 'Unavailable'}
                </span>
            </td>
            <td>${room.averageRating ? '⭐ ' + room.averageRating.toFixed(1) : 'No rating'}</td>
            <td>${room.totalReviews || 0} reviews</td>
            <td>
                <button class="btn-action" onclick="viewDetails('${room.id}')">View Details</button>
                <button class="btn-action btn-danger" onclick="confirmDelete('${room.id}', '${room.roomNumber}')">🗑️</button>
            </td>
        `;
        tbody.appendChild(row);
    });
}

function displayPagination(data) {
    const pagination = document.getElementById('pagination');

    if (!data.totalCount || data.totalCount === 0) {
        pagination.innerHTML = '';
        return;
    }

    let html = '<div class="pagination-container">';

    html += `<span style="margin-right: 20px; color: #495057; font-weight: 600;">
        Page ${data.currentPage} of ${data.totalPages} (${data.totalCount} total rooms)
    </span>`;

    // Previous button
    if (data.currentPage > 1) {
        html += `<button class="pagination-button" onclick="loadRooms(${data.currentPage - 1})">‹ Previous</button>`;
    } else {
        html += `<button class="pagination-button" disabled>‹ Previous</button>`;
    }

    // Page numbers
    const startPage = Math.max(1, data.currentPage - 2);
    const endPage = Math.min(data.totalPages, data.currentPage + 2);

    if (startPage > 1) {
        html += `<button class="pagination-button" onclick="loadRooms(1)">1</button>`;
        if (startPage > 2) {
            html += `<span style="padding: 10px; color: #7f8c8d;">...</span>`;
        }
    }

    for (let i = startPage; i <= endPage; i++) {
        const activeClass = i === data.currentPage ? 'active' : '';
        html += `<button class="pagination-button ${activeClass}" onclick="loadRooms(${i})">${i}</button>`;
    }

    if (endPage < data.totalPages) {
        if (endPage < data.totalPages - 1) {
            html += `<span style="padding: 10px; color: #7f8c8d;">...</span>`;
        }
        html += `<button class="pagination-button" onclick="loadRooms(${data.totalPages})">${data.totalPages}</button>`;
    }

    // Next button
    if (data.currentPage < data.totalPages) {
        html += `<button class="pagination-button" onclick="loadRooms(${data.currentPage + 1})">Next ›</button>`;
    } else {
        html += `<button class="pagination-button" disabled>Next ›</button>`;
    }

    html += '</div>';
    pagination.innerHTML = html;
}

function displayResultsInfo(data) {
    const info = document.getElementById('resultsInfo');
    if (data.totalCount === 0) {
        info.innerHTML = 'No results found';
    } else {
        info.innerHTML = `📊 Showing ${data.startItem} to ${data.endItem} of ${data.totalCount} rooms (Page ${data.currentPage} of ${data.totalPages})`;
    }
    info.style.display = 'block';
}

function clearFilters() {
    document.getElementById('filterBy').value = '';
    document.getElementById('searchTerm').value = '';
    document.getElementById('sortBy').value = 'roomnumber';
    document.getElementById('sortOrder').value = 'asc';
    document.getElementById('pageSize').value = '10';
    loadRooms(1);
}

function confirmDelete(roomId, roomNumber) {
    if (confirm(`Are you sure you want to delete room "${roomNumber}"? This action cannot be undone.`)) {
        deleteRoom(roomId);
    }
}

function deleteRoom(roomId) {
    const formData = new FormData();
    formData.append('id', roomId);

    fetch('/Room/Delete', {
        method: 'POST',
        body: formData
    })
        .then(response => {
            if (response.ok) {
                loadRooms(currentPage);
                showSuccess('Room deleted successfully!');
            } else {
                showError('Failed to delete room. Please try again.');
            }
        })
        .catch(error => {
            showError('Error deleting room: ' + error.message);
        });
}

function viewDetails(roomId) {
    window.location.href = `/Room/Details?id=${roomId}`;
}

// Utility functions
function showLoading(show) {
    document.getElementById('loading').style.display = show ? 'block' : 'none';
}

function hideError() {
    document.getElementById('errorMessage').style.display = 'none';
}

function showError(message) {
    const errorDiv = document.getElementById('errorMessage');
    errorDiv.textContent = '⚠️ ' + message;
    errorDiv.style.display = 'block';

    setTimeout(() => {
        errorDiv.style.display = 'none';
    }, 5000);
}

function showSuccess(message) {
    const successDiv = document.createElement('div');
    successDiv.className = 'success-message';
    successDiv.textContent = '✅ ' + message;
    document.body.appendChild(successDiv);

    setTimeout(() => {
        if (document.body.contains(successDiv)) {
            document.body.removeChild(successDiv);
        }
    }, 3000);
}