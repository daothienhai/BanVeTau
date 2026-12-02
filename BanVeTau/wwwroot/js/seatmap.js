// =====================================================================
// seatmap.js - Vẽ sơ đồ ghế, dữ liệu lấy bằng Fetch API (JSON)
// =====================================================================

/**
 * @param {string} url        URL trả JSON { tripId, totalSeats, bookedSeats: [] }
 * @param {HTMLElement} box   Vùng hiển thị sơ đồ ghế
 * @param {function|null} onSelect  Hàm gọi khi chọn ghế (null = chỉ xem)
 * @param {number} selected   Ghế đang chọn (khi form bị trả về do lỗi)
 */
async function loadSeatMap(url, box, onSelect, selected) {
    box.innerHTML = '<div class="spinner-border text-primary"></div>';
    try {
        const response = await fetch(url, { headers: { 'Accept': 'application/json' } });
        if (!response.ok) throw new Error(response.status);
        const data = await response.json();

        const booked = new Set(data.bookedSeats);
        box.innerHTML = '';

        for (let i = 1; i <= data.totalSeats; i++) {
            const seat = document.createElement('div');
            seat.className = 'seat';
            seat.textContent = i;
            seat.dataset.seat = i;

            if (booked.has(i)) {
                seat.classList.add('booked');
                seat.title = 'Ghế đã bán';
            } else if (onSelect) {
                if (i === selected) seat.classList.add('selected');
                seat.addEventListener('click', () => {
                    box.querySelectorAll('.seat.selected').forEach(s => s.classList.remove('selected'));
                    seat.classList.add('selected');
                    onSelect(i);
                });
            }
            box.appendChild(seat);
        }

        // Ghế đang chọn vừa bị người khác đặt
        if (onSelect && selected && booked.has(selected)) onSelect(0);
        return data;
    } catch (err) {
        box.innerHTML = '<div class="alert alert-danger mb-0">Không tải được sơ đồ ghế.</div>';
        return null;
    }
}
