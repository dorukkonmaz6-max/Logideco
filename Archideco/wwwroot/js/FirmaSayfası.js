
        document.querySelectorAll('.nav-tabs-custom .nav-link').forEach(tab => {
        tab.addEventListener('click', function (e) {
            e.preventDefault();

            document.querySelectorAll('.nav-tabs-custom .nav-link').forEach(t => t.classList.remove('active'));
            this.classList.add('active');

            const section = this.getAttribute('data-section');
            document.querySelectorAll('.products-section').forEach(s => s.style.display = 'none');
            document.getElementById(section).style.display = 'block';
        });
        });
