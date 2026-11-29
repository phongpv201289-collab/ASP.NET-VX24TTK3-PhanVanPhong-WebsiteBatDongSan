document.addEventListener('click', async (e) => {
    const btn = e.target.closest('[data-favorite]');
    if (!btn || btn.disabled) return;
    const token = document.querySelector('#csrf input[name="__RequestVerificationToken"]')?.value;
    btn.disabled = true;
    try {
        const res = await fetch(btn.dataset.url, {
            method: 'POST', headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token },
            body: JSON.stringify({ id: Number(btn.dataset.favorite) })
        });
        if (res.status === 401) {
            hienThongBao('Vui lòng đăng nhập để sử dụng chức năng này.', 'warning');
            if (btn.dataset.login) { setTimeout(() => location.assign(btn.dataset.login), 3000); return; }
        } else {
            const data = await res.json();
            if (typeof data.daThich === 'boolean') {
                btn.classList.toggle('is-liked', data.daThich); btn.setAttribute('aria-pressed', String(data.daThich));
                if (!data.daThich && btn.closest('.saved-item')) {
                    const grid = btn.closest('.property-grid');
                    btn.closest('.saved-item').remove();
                    if (!grid.children.length) { const p = document.createElement('div'); p.className = 'empty'; p.textContent = 'Bạn chưa lưu bất động sản nào.'; grid.replaceWith(p); }
                }
            }
            hienThongBao(data.thongBao || 'Đã xảy ra lỗi, vui lòng thử lại sau.', data.loai || 'danger');
        }
    } catch { hienThongBao('Đã xảy ra lỗi, vui lòng thử lại sau.', 'danger'); }
    btn.disabled = false;
});
const modal = document.getElementById('confirmModal');
if (modal) {
    let form;
    document.addEventListener('submit', e => {
        if (!e.target.matches('form[data-confirm]')) return;
        e.preventDefault(); form = e.target;
        document.getElementById('confirm-message').textContent = form.dataset.confirm;
        bootstrap.Modal.getOrCreateInstance(modal).show();
    });
    document.getElementById('confirm-submit').addEventListener('click', () => form?.submit());
}
const rejectModal = document.getElementById('rejectModal');
rejectModal?.addEventListener('show.bs.modal', e => {
    const form = rejectModal.querySelector('form');
    form.action = e.relatedTarget.dataset.action; form.reset();
    document.getElementById('reject-error').textContent = '';
});
rejectModal?.addEventListener('shown.bs.modal', () => rejectModal.querySelector('textarea').focus());
rejectModal?.querySelector('form').addEventListener('submit', e => {
    const reason = document.getElementById('reject-reason');
    if (reason.value.trim() && reason.value.trim().length <= 250) return;
    e.preventDefault();
    document.getElementById('reject-error').textContent = 'Vui lòng nhập lý do từ chối từ 1 đến 250 ký tự.';
    reason.focus();
});
