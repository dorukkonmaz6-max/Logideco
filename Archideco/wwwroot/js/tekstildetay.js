// Thumbnail tıklama olayları
document.addEventListener('DOMContentLoaded', function () {
    const thumbnails = document.querySelectorAll('.thumbnail');
    const mainImage = document.querySelector('.main-image');

    thumbnails.forEach((thumb, index) => {
        thumb.addEventListener('click', function () {
            // Aktif thumbnail'i güncelle
            thumbnails.forEach(t => t.classList.remove('active'));
            this.classList.add('active');

            // Ana resmi değiştir (gerçek uygulamada farklı resimler olacak)
            mainImage.src = this.src.replace('100x100', '600x800');
        });
    });

    // Tab değişimi için smooth scroll
    const tabLinks = document.querySelectorAll('.nav-tabs .nav-link');
    tabLinks.forEach(link => {
        link.addEventListener('click', function (e) {
            setTimeout(() => {
                const tabContent = document.querySelector('.tab-content');
                tabContent.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
            }, 200);
        });
    });

    // Video oynatma simülasyonu
    const videoItems = document.querySelectorAll('.video-item');
    videoItems.forEach(item => {
        item.addEventListener('click', function () {
            alert('Video oynatılıyor...');
        });
    });

    // Makale tıklama
    const articleCards = document.querySelectorAll('.article-card');
    articleCards.forEach(card => {
        card.addEventListener('click', function () {
            alert('Makale sayfasına yönlendiriliyorsunuz...');
        });
    });

    // Listeye ekle butonu
    const addToListBtn = document.querySelector('.btn-outline-dark');
    let isInList = false;

    addToListBtn.addEventListener('click', function () {
        isInList = !isInList;
        if (isInList) {
            this.innerHTML = '<i class="fa-solid fa-bookmark"></i> Listeden Çıkar';
            this.classList.add('active');
        } else {
            this.innerHTML = '<i class="fa-regular fa-bookmark"></i> Listeye Ekle';
            this.classList.remove('active');
        }
    });

    // Takip et butonu
    const followBtn = document.querySelector('.takip-et-btn');
    let isFollowing = false;

    followBtn.addEventListener('click', function (e) {
        e.preventDefault();
        isFollowing = !isFollowing;
        if (isFollowing) {
            this.innerHTML = '<i class="fa-solid fa-user-check"></i> Takip Ediliyor';
            this.style.background = '#f0f0f0';
        } else {
            this.innerHTML = '<i class="fa-regular fa-user"></i> Takip Et';
            this.style.background = 'transparent';
        }
    });

    // Tüm özellikleri gör
    const seeAllFeatures = document.querySelector('.see-all-features');
    seeAllFeatures.addEventListener('click', function (e) {
        e.preventDefault();
        // Özellikler sekmesine geç
        const featuresTab = document.querySelector('a[href="#features"]');
        const tab = new bootstrap.Tab(featuresTab);
        tab.show();

        // Sayfayı yukarı kaydır
        setTimeout(() => {
            document.querySelector('.product-tabs').scrollIntoView({ behavior: 'smooth' });
        }, 300);
    });

    // Döküman indirme butonları
    const downloadBtns = document.querySelectorAll('.btn-download');
    downloadBtns.forEach(btn => {
        btn.addEventListener('click', function (e) {
            e.preventDefault();
            const action = this.textContent.trim();
            const docName = this.closest('.document-item').querySelector('span').textContent;

            if (action === 'Görüntüle') {
                alert(`${docName} görüntüleniyor...`);
            } else {
                alert(`${docName} indiriliyor...`);
            }
        });
    });

    // Resim zoom efekti (opsiyonel)
    const mainImageContainer = document.querySelector('.main-image-container');
    let isZoomed = false;

    mainImageContainer.addEventListener('click', function () {
        isZoomed = !isZoomed;
        if (isZoomed) {
            this.style.transform = 'scale(1.5)';
            this.style.cursor = 'zoom-out';
        } else {
            this.style.transform = 'scale(1)';
            this.style.cursor = 'zoom-in';
        }
    });

    // Klavye navigasyonu
    document.addEventListener('keydown', function (e) {
        if (e.key === 'ArrowLeft' || e.key === 'ArrowRight') {
            const activeThumbnail = document.querySelector('.thumbnail.active');
            const allThumbnails = Array.from(document.querySelectorAll('.thumbnail'));
            const currentIndex = allThumbnails.indexOf(activeThumbnail);

            let newIndex;
            if (e.key === 'ArrowLeft') {
                newIndex = currentIndex > 0 ? currentIndex - 1 : allThumbnails.length - 1;
            } else {
                newIndex = currentIndex < allThumbnails.length - 1 ? currentIndex + 1 : 0;
            }

            allThumbnails[newIndex].click();
        }
    });
});