// =====================================================================
// site.js - Các hàm JavaScript dùng chung cho toàn ứng dụng
// =====================================================================

/**
 * Lấy AntiForgery token (được ASP.NET Core sinh trong form) để gửi kèm request Ajax POST.
 * Server kiểm tra token qua header "RequestVerificationToken" (cấu hình trong Program.cs).
 */
function getAntiForgeryToken() {
    const input = document.querySelector('input[name="__RequestVerificationToken"]');
    return input ? input.value : '';
}

/** Hiển thị thông báo nhanh (Bootstrap Toast). */
function showToast(message, success = true) {
    const container = document.getElementById('toastContainer');
    const toast = document.createElement('div');
    toast.className = `toast align-items-center text-bg-${success ? 'success' : 'danger'} border-0`;
    toast.setAttribute('role', 'alert');
    toast.innerHTML =
        '<div class="d-flex"><div class="toast-body"></div>' +
        '<button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button></div>';
    // Dùng textContent (không dùng innerHTML) để chống XSS khi hiển thị dữ liệu từ server
    toast.querySelector('.toast-body').textContent = message;
    container.appendChild(toast);
    const bsToast = new bootstrap.Toast(toast, { delay: 4000 });
    bsToast.show();
    toast.addEventListener('hidden.bs.toast', () => toast.remove());
}

/**
 * Gửi POST bằng Fetch API kèm AntiForgery token, nhận về JSON { success, message, data }.
 */
async function postAction(url, data = {}) {
    const body = new URLSearchParams(data);
    try {
        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'RequestVerificationToken': getAntiForgeryToken()
            },
            body: body
        });
        if (!response.ok) {
            return { success: false, message: `Lỗi ${response.status}: không thực hiện được yêu cầu.` };
        }
        return await response.json();
    } catch (err) {
        console.error(err);
        return { success: false, message: 'Không kết nối được máy chủ.' };
    }
}

/**
 * Danh sách có tìm kiếm + phân trang bằng Ajax (jQuery).
 *   options.container : vùng chứa bảng (Partial View)
 *   options.url       : action trả Partial View
 *   options.form      : form bộ lọc (tùy chọn)
 * Trả về hàm reload() để tải lại trang hiện tại.
 */
function initAjaxList(options) {
    const $container = $(options.container);
    const $form = options.form ? $(options.form) : null;
    let currentPage = 1;

    function load(page) {
        currentPage = page || 1;
        const query = ($form ? $form.serialize() + '&' : '') + 'page=' + currentPage;
        $container.addClass('loading');
        $.get(options.url, query)
            .done(html => $container.html(html))
            .fail(xhr => $container.html(
                '<div class="alert alert-danger">Không tải được dữ liệu (mã lỗi ' + xhr.status + ').</div>'))
            .always(() => $container.removeClass('loading'));
    }

    if ($form) {
        $form.on('submit', e => { e.preventDefault(); load(1); });
        // Tự tìm khi gõ (chờ 400ms sau lần gõ cuối) hoặc đổi lựa chọn
        let timer;
        $form.find('input[type=text], input[type=search]').on('input', () => {
            clearTimeout(timer);
            timer = setTimeout(() => load(1), 400);
        });
        $form.find('select, input[type=date]').on('change', () => load(1));
    }

    // Bấm số trang
    $container.on('click', 'a[data-page]', function (e) {
        e.preventDefault();
        if ($(this).closest('.page-item').hasClass('disabled')) return;
        load(parseInt($(this).data('page'), 10));
    });

    // Nút thao tác Ajax (Xóa, Hủy...) có data-action-url
    $container.on('click', '[data-action-url]', async function () {
        const $btn = $(this);
        const confirmText = $btn.data('confirm');
        if (confirmText && !confirm(confirmText)) return;

        $btn.prop('disabled', true);
        const result = await postAction($btn.data('action-url'));
        showToast(result.message, result.success);
        $btn.prop('disabled', false);
        if (result.success) load(currentPage);
    });

    load(1);
    return { reload: () => load(currentPage) };
}
