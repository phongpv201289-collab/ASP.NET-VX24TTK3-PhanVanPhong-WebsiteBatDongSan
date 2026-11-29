function tuAn(el) {
    setTimeout(() => { el.classList.add('thong-bao-an'); setTimeout(() => el.remove(), 300); }, 3000);
}
function hienThongBao(noiDung, loai = 'info') {
    document.getElementById('thongBao')?.remove();
    const el = document.createElement('div');
    el.id = 'thongBao'; el.className = 'alert alert-' + loai + ' thong-bao-noi';
    el.setAttribute('role', 'status'); el.textContent = noiDung;
    document.body.append(el); tuAn(el);
}
document.addEventListener('DOMContentLoaded', () => {
    const el = document.getElementById('thongBao'); if (el) tuAn(el);
});
