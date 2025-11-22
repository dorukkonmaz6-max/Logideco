document.addEventListener("DOMContentLoaded", () => {
    const kategoriToggleBtn = document.getElementById("kategoriToggleBtn");
    const moreMenuPanel = document.getElementById("moreMenuPanel");
    const toggleBtn = document.getElementById("menuToggleBtn");
    const menuPanel = document.getElementById("menuPanel");

    if (kategoriToggleBtn && moreMenuPanel && toggleBtn && menuPanel) {
        // Kategori toggle butonuna tıklanınca
        kategoriToggleBtn.addEventListener("click", function (e) {
            e.stopPropagation();
            moreMenuPanel.classList.toggle("d-none");
            menuPanel.classList.add("d-none");
        });

        // Menü toggle butonuna tıklanınca
        toggleBtn.addEventListener("click", function (e) {
            e.stopPropagation();
            menuPanel.classList.toggle("d-none");
            moreMenuPanel.classList.add("d-none");
        });

        // Sayfaya tıklanınca panelleri kapat
        document.addEventListener("click", function (e) {
            if (
                !moreMenuPanel.contains(e.target) &&
                !kategoriToggleBtn.contains(e.target)
            ) {
                moreMenuPanel.classList.add("d-none");
            }

            if (
                !menuPanel.contains(e.target) &&
                !toggleBtn.contains(e.target)
            ) {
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
                li.addEventListener("click", () => {
                    document.querySelector(".search-input").value = item;
                    historyPanel.style.display = "none";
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
    document.querySelectorAll(".search-input").forEach(input => {
        input.addEventListener("focus", () => {
            if (window.innerWidth < 768) {
                loadHistory();
                if (historyPanel) historyPanel.style.display = "block";
            }
        });
    });
    document.querySelectorAll("form[role='search']").forEach(form => {
        form.addEventListener("submit", e => {
            e.preventDefault();
            const input = form.querySelector(".search-input");
            const term = input.value.trim();
            if (!term) return;

            let items = JSON.parse(localStorage.getItem(historyKey)) || [];
            items = items.filter(i => i !== term);
            items.unshift(term);
            items = items.slice(0, 10);
            localStorage.setItem(historyKey, JSON.stringify(items));
            input.value = "";

            if (historyPanel) historyPanel.style.display = "none";
            if (mobileSearchContainer) mobileSearchContainer.style.display = "none";
        });
    });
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
                mobileSearchContainer.querySelector(".search-input").focus();
            }
        });

        mobileSearchContainer.querySelector(".search-input").addEventListener("focus", () => {
            loadHistory();
            if (historyPanel) historyPanel.style.display = "block";
        });
    }
    /* CAROUSEL (SADECE MASAÜSTÜ) */
    const carousel = document.getElementById('carouselExampleCaptions');
    if (carousel) {
        const thumbnails = document.querySelectorAll('.carousel-thumb');
        carousel.addEventListener('slid.bs.carousel', function (e) {
            thumbnails.forEach((thumb, index) => {
                if (index === e.to) {
                    thumb.style.border = '2px solid black';
                } else {
                    thumb.style.border = '2px solid transparent';
                }
            });
        });
    }
    /* SWIPER CAROUSEL (SADECE MOBİL) */
    const swiperElement = document.querySelector('.swiper');
    if (swiperElement && typeof Swiper !== "undefined") {
        const swiper = new Swiper(swiperElement, {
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


    const slider = document.getElementById('sliderContent');
    const prevBtn = document.getElementById('prevBtn');
    const nextBtn = document.getElementById('nextBtn');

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

    const searchInput = document.querySelector('.search-input');
    const searchForm = document.querySelector('form');
    const historyBox = document.getElementById('search-history');

    let searchHistory = JSON.parse(localStorage.getItem('searchHistory')) || [];

    function updateHistoryBox() {
        historyBox.innerHTML = '';

        if (searchHistory.length === 0) {
            historyBox.style.display = 'none';
            return;
        }

        searchHistory.slice(-5).reverse().forEach(item => {
            const div = document.createElement('div');
            div.className = 'p-2 border-bottom text-start cursor-pointer';
            div.textContent = item;
            div.style.cursor = 'pointer';
            div.onclick = () => {
                searchInput.value = item;
                historyBox.style.display = 'none';
            };
            historyBox.appendChild(div);
        });

        historyBox.style.display = 'block';
    }

    searchInput.addEventListener('focus', () => {
        updateHistoryBox();
    });

    searchInput.addEventListener('input', () => {
        updateHistoryBox();
    });

    searchForm.addEventListener('submit', (e) => {
        e.preventDefault();

        const term = searchInput.value.trim();
        if (term && !searchHistory.includes(term)) {
            searchHistory.push(term);
            localStorage.setItem('searchHistory', JSON.stringify(searchHistory));
        }

        // Burada arama işlemini gerçekleştirebilirsin
        historyBox.style.display = 'none';
    });

    document.addEventListener('click', (e) => {
        if (!searchForm.contains(e.target)) {
            historyBox.style.display = 'none';
        }
    });


    const historyItems = document.getElementById('history-items');

    function updateHistoryBox() {
        historyItems.innerHTML = '';

        if (searchHistory.length === 0) {
            historyBox.style.display = 'none';
            return;
        }

        searchHistory.slice(-5).reverse().forEach(item => {
            const div = document.createElement('div');
            div.className = 'p-2 border-bottom text-start cursor-pointer';
            div.textContent = item;
            div.style.cursor = 'pointer';
            div.onclick = () => {
                searchInput.value = item;
                historyBox.style.display = 'none';
            };
            historyItems.appendChild(div);
        });

        historyBox.style.display = 'block';
    }

    const clearHistoryBtn = document.getElementById('clear-history');

    clearHistoryBtn.addEventListener('click', () => {
        // localStorage'daki arama geçmişini temizle
        localStorage.removeItem('searchHistory');

        // Array'i sıfırla
        searchHistory = [];

        // Geçmiş kutusunu güncelle
        updateHistoryBox();
    });
});


