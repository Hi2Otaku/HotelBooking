document.addEventListener('DOMContentLoaded', function () {
    const alertShownKey = 'roomCreateAlertShown';

    const successMessage = document.getElementById('room-create-success-message')?.value;
    const errorMessage = document.getElementById('room-create-error-message')?.value;

    if (successMessage && !sessionStorage.getItem(alertShownKey)) {
        Swal.fire({
            title: 'Success!',
            text: successMessage,
            icon: 'success',
            confirmButtonText: 'OK',
            confirmButtonColor: '#28a745'
        }).then((result) => {
            if (result.isConfirmed) {
                document.getElementById('createRoomForm').reset();
                const availableCheckbox = document.querySelector('input[name="IsAvailable"]');
                if (availableCheckbox) {
                    availableCheckbox.checked = false;
                }
                sessionStorage.setItem(alertShownKey, '1');
            }
        });
    }

    if (errorMessage && !sessionStorage.getItem(alertShownKey)) {
        Swal.fire({
            title: 'Error!',
            text: errorMessage,
            icon: 'error',
            confirmButtonText: 'OK',
            confirmButtonColor: '#dc3545'
        });
        sessionStorage.setItem(alertShownKey, '1');
    }

    document.getElementById('createRoomForm').addEventListener('submit', function () {
        sessionStorage.removeItem(alertShownKey);
    });

    document.getElementById('createRoomBtn').addEventListener('click', function () {
        let form = document.getElementById('createRoomForm');

        let roomId = document.querySelector('input[name="RoomId"]').value.trim();
        if (!roomId) {
            Swal.fire({
                title: 'Validation Error!',
                text: 'Room ID is required.',
                icon: 'warning',
                confirmButtonText: 'OK',
                confirmButtonColor: '#ffc107'
            });
            return;
        }

        let roomNumber = document.querySelector('input[name="RoomNumber"]').value.trim();
        if (!roomNumber) {
            Swal.fire({
                title: 'Validation Error!',
                text: 'Room Number is required.',
                icon: 'warning',
                confirmButtonText: 'OK',
                confirmButtonColor: '#ffc107'
            });
            return;
        }

        let roomTypeId = document.querySelector('select[name="RoomTypeId"]').value;
        if (!roomTypeId) {
            Swal.fire({
                title: 'Validation Error!',
                text: 'Please select a Room Type.',
                icon: 'warning',
                confirmButtonText: 'OK',
                confirmButtonColor: '#ffc107'
            });
            return;
        }

        Swal.fire({
            title: 'Create Room?',
            text: `Are you sure you want to create room ${roomNumber}?`,
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: '#28a745',
            cancelButtonColor: '#6c757d',
            confirmButtonText: 'Yes, Create!',
            cancelButtonText: 'Cancel'
        }).then((result) => {
            if (result.isConfirmed) {
                Swal.fire({
                    title: 'Creating Room...',
                    text: 'Please wait while we create the room.',
                    allowOutsideClick: false,
                    allowEscapeKey: false,
                    showConfirmButton: false,
                    didOpen: () => {
                        Swal.showLoading();
                    }
                });

                form.submit();
            }
        });
    });
});
