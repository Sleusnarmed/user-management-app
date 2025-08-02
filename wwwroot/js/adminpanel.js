document.addEventListener('DOMContentLoaded', () => {
    document.getElementById('selectAllCheckbox')?.addEventListener('change', (e) => {
        document.querySelectorAll('.user-checkbox').forEach(cb => cb.checked = e.target.checked);
    });

    document.querySelectorAll('[data-handler]').forEach(btn => {
        btn.addEventListener('click', function() {
            const ids = [...document.querySelectorAll('.user-checkbox:checked')].map(cb => cb.value);
            if (!ids.length) return Swal.fire('Error', 'Please select at least one user.', 'error');
            
            const form = document.getElementById('actionForm');
            form.innerHTML += ids.map(id => `<input type="hidden" name="selectedUserIds" value="${id}">`).join('');
            form.action = `?handler=${this.dataset.handler}`;
            form.submit();
        });
    });

    const params = new URLSearchParams(window.location.search);
    if (params.has('action')) {
        Swal.fire('Success', `Users ${params.get('action')}ed successfully`, 'success');
        history.replaceState(null, '', location.pathname);
    }
});