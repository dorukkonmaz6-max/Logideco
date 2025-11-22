document.addEventListener("DOMContentLoaded", () => {
    const kategoriToggleBtn = document.getElementById("kategoriToggleBtn");
    const moreMenuPanel = document.getElementById("moreMenuPanel");
    const toggleBtn = document.getElementById("menuToggleBtn");
    const menuPanel = document.getElementById("menuPanel");

    if (kategoriToggleBtn && moreMenuPanel && toggleBtn && menuPanel) {
        kategoriToggleBtn.addEventListener("click", (e) => {
            e.stopPropagation();
            moreMenuPanel.classList.toggle("d-none");
            menuPanel.classList.add("d-none");
        });

        toggleBtn.addEventListener("click", (e) => {
            e.stopPropagation();
            menuPanel.classList.toggle("d-none");
            moreMenuPanel.classList.add("d-none");
        });

        document.addEventListener("click", (e) => {
            if (!moreMenuPanel.contains(e.target) && !kategoriToggleBtn.contains(e.target)) {
                moreMenuPanel.classList.add("d-none");
            }
            if (!menuPanel.contains(e.target) && !toggleBtn.contains(e.target)) {
                menuPanel.classList.add("d-none");
            }
        });
    }

    /* NAVBAR VE ARAMA MENÜSÜ (MOBİL - MASAÜSTÜ) */
    const historyKey = "searchHistory";
    const historyPanel = document.getElementById("searchHistoryPanel");
    const historyList = document.getElementById("searchHistoryList");
    const clearBtn = document.getElementById("clearHistory");
    const mobileBtn = document.getElementById("mobileSearchBtn");
    const mobileSearchContainer = document.getElementById("mobileSearchContainer");

    function loadHistory() {
        const items = JSON.parse(localStorage.getItem(historyKey)) || [];
        historyList.innerHTML = "";

        if (items.length === 0) {
            historyList.innerHTML = "<li class='text-muted'>Geçmiş yok</li>";
        } else {
            items.forEach(item => {
                const li = document.createElement("li");
                li.textContent = item;
                li.style.cursor = "pointer";
                li.addEventListener("click", () => {
                    // Aktif inputu bul ve değeri ata
                    const activeInput = document.querySelector(".search-input:focus") || document.querySelector(".search-input");
                    if (activeInput) activeInput.value = item;
                    if (historyPanel) historyPanel.style.display = "none";
                    if (mobileSearchContainer) mobileSearchContainer.style.display = "none";
                });
                historyList.appendChild(li);
            });
        }
    }

    if (clearBtn) {
        clearBtn.addEventListener("click", () => {
            localStorage.removeItem(historyKey);
            loadHistory();
        });
    }

    // Search inputlara focus olunca (mobilde) geçmişi göster
    document.querySelectorAll(".search-input").forEach(input => {
        input.addEventListener("focus", () => {
            if (window.innerWidth < 768) {
                loadHistory();
                if (historyPanel) historyPanel.style.display = "block";
            }
        });
    });

    // Form submit işlemi (arama)
    document.querySelectorAll("form[role='search']").forEach(form => {
        form.addEventListener("submit", (e) => {
            e.preventDefault();

            const input = form.querySelector(".search-input");
            const term = input.value.trim();
            if (!term) return;

            let items = JSON.parse(localStorage.getItem(historyKey)) || [];
            items = items.filter(i => i !== term);
            items.unshift(term);
            items = items.slice(0, 10);
            localStorage.setItem(historyKey, JSON.stringify(items));

            // Form gönderimi yerine yönlendirme yap
            window.location.href = "/Search/Results?query=" + encodeURIComponent(term);
        });
    });

    // Sayfaya tıklanırsa geçmiş ve mobil arama panelini kapat
    document.addEventListener("click", (e) => {
        if (
            historyPanel && !historyPanel.contains(e.target) &&
            (!mobileSearchContainer || !mobileSearchContainer.contains(e.target)) &&
            !e.target.classList.contains("search-input") &&
            e.target !== mobileBtn
        ) {
            if (historyPanel) historyPanel.style.display = "none";
            if (mobileSearchContainer) mobileSearchContainer.style.display = "none";
        }
    });

    if (mobileBtn && mobileSearchContainer) {
        mobileBtn.addEventListener("click", () => {
            const isVisible = mobileSearchContainer.style.display === "block";
            if (isVisible) {
                mobileSearchContainer.style.display = "none";
                if (historyPanel) historyPanel.style.display = "none";
            } else {
                mobileSearchContainer.style.display = "block";
                if (historyPanel) historyPanel.style.display = "none";
                const input = mobileSearchContainer.querySelector(".search-input");
                if (input) input.focus();
            }
        });

        const mobileInput = mobileSearchContainer.querySelector(".search-input");
        if (mobileInput) {
            mobileInput.addEventListener("focus", () => {
                loadHistory();
                if (historyPanel) historyPanel.style.display = "block";
            });
        }
    }

    /* CAROUSEL (SADECE MASAÜSTÜ) */
    const carousel = document.getElementById('carouselExampleCaptions');
    if (carousel) {
        const thumbnails = document.querySelectorAll('.carousel-thumb');
        carousel.addEventListener('slid.bs.carousel', (e) => {
            thumbnails.forEach((thumb, index) => {
                thumb.style.border = (index === e.to) ? '2px solid black' : '2px solid transparent';
            });
        });
    }

    /* SWIPER CAROUSEL (SADECE MOBİL) */
    const swiperElement = document.querySelector('.swiper');
    if (swiperElement && typeof Swiper !== "undefined") {
        new Swiper(swiperElement, {
            slidesPerView: 'auto',
            spaceBetween: 16,
            centeredSlides: true,
            loop: true,
            pagination: {
                el: '.swiper-pagination',
                clickable: true,
            },
            grabCursor: true,
            observer: true,
            observeParents: true
        });
    }

    /* Ürün slider kontrolleri */
    document.querySelectorAll(".product-section").forEach(section => {
        const container = section.querySelector(".productCarousel");
        const btnLeft = section.querySelector(".scrollLeft");
        const btnRight = section.querySelector(".scrollRight");
        const cardWidth = 250 + 16;

        if (container && btnLeft && btnRight) {
            btnLeft.addEventListener("click", () => {
                container.scrollBy({ left: -cardWidth * 2, behavior: 'smooth' });
            });
            btnRight.addEventListener("click", () => {
                container.scrollBy({ left: cardWidth * 2, behavior: 'smooth' });
            });
        }
    });

    /* Kaydırıcı (slider) kontrolü */
    const slider = document.getElementById('sliderContent');
    const prevBtn = document.getElementById('prevBtn');
    const nextBtn = document.getElementById('nextBtn');

    if (slider && prevBtn && nextBtn) {
        let currentIndex = 0;

        function updateSlider() {
            const cardWidth = slider.children[0].offsetWidth + 16; // Kart + margin
            slider.style.transform = `translateX(-${currentIndex * cardWidth}px)`;
        }

        nextBtn.addEventListener('click', () => {
            if (currentIndex < slider.children.length - 2) {
                currentIndex++;
                updateSlider();
            }
        });

        prevBtn.addEventListener('click', () => {
            if (currentIndex > 0) {
                currentIndex--;
                updateSlider();
            }
        });
    }
});
