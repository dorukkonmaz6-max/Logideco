

        const slider = document.querySelector('.category-slider');
        const prevBtn = document.querySelector('.slider-control.prev');
        const nextBtn = document.querySelector('.slider-control.next');

        let scrollAmount = 0;
        const scrollStep = 235; // card width + gap

        nextBtn.addEventListener('click', () => {
            scrollAmount += scrollStep;
            slider.scrollTo({
                left: scrollAmount,
                behavior: 'smooth'
            });
        });

        prevBtn.addEventListener('click', () => {
            scrollAmount -= scrollStep;
            if (scrollAmount < 0) scrollAmount = 0;
            slider.scrollTo({
                left: scrollAmount,
                behavior: 'smooth'
            });
        });


        slider.addEventListener('scroll', () => {
            if (slider.scrollLeft <= 0) {
                prevBtn.style.opacity = '0.5';
            } else {
                prevBtn.style.opacity = '1';
            }

            if (slider.scrollLeft >= slider.scrollWidth - slider.clientWidth - 10) {
                nextBtn.style.opacity = '0.5';
            } else {
                nextBtn.style.opacity = '1';
            }
        });
