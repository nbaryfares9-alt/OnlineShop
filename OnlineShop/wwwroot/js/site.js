// Small behaviours of the shop pages.
// The code runs after the page was loaded, so the elements already exist.
document.addEventListener('DOMContentLoaded', () => {

    // 1. A form that removes or deletes something asks for confirmation first.
    //    The question is written in the form's data-confirm attribute.
    document.querySelectorAll('form[data-confirm]').forEach(form => {
        form.addEventListener('submit', event => {
            if (!confirm(form.dataset.confirm)) {
                event.preventDefault();   // the user cancelled: the form is not sent
            }
        });
    });

    // 2. Product page: "Buy Now" takes the quantity that was typed next to it.
    //    /Checkout?productId=5  ->  /Checkout?productId=5&quantity=2
    const buyNow = document.getElementById('buyNow');
    const quantity = document.getElementById('quantity');

    if (buyNow && quantity) {
        buyNow.addEventListener('click', () => {
            buyNow.href += '&quantity=' + encodeURIComponent(quantity.value);
        });
    }

    // 3. Product page: the - and + buttons change the quantity, between 1 and the stock.
    const minus = document.getElementById('quantityMinus');
    const plus = document.getElementById('quantityPlus');

    if (minus && plus && quantity) {
        minus.addEventListener('click', () => {
            quantity.value = Math.max(Number(quantity.min), Number(quantity.value) - 1);
        });

        plus.addEventListener('click', () => {
            quantity.value = Math.min(Number(quantity.max), Number(quantity.value) + 1);
        });
    }

    // 4. Product page: several pictures. A click on a small picture, or on an arrow, shows that picture in the large frame.
    const mainPicture = document.getElementById('mainPicture');
    const smallPictures = Array.from(document.querySelectorAll('.picture-small'));
    let shownPicture = 0;

    function showPicture(number) {
        // After the last picture comes the first one, and the other way round
        shownPicture = (number + smallPictures.length) % smallPictures.length;
        mainPicture.src = smallPictures[shownPicture].dataset.picture;

        smallPictures.forEach((small, index) => {
            small.classList.toggle('active', index === shownPicture);
        });
    }

    if (mainPicture && smallPictures.length > 0) {
        smallPictures.forEach((small, index) => {
            small.addEventListener('click', () => showPicture(index));
        });

        document.getElementById('previousPicture').addEventListener('click', () => showPicture(shownPicture - 1));
        document.getElementById('nextPicture').addEventListener('click', () => showPicture(shownPicture + 1));
    }

    // 5. Catalog: choosing another order in "Sort by" sends the filters form at once.
    //    The same for a category picture.
    const sort = document.getElementById('sort');

    if (sort) {
        sort.addEventListener('change', () => {
            document.getElementById('filtersForm').submit();
        });
    }

    document.querySelectorAll('.category-choice input').forEach(choice => {
        choice.addEventListener('change', () => {
            document.getElementById('filtersForm').submit();
        });
    });

    // 6. Password fields: the "Show" button shows the typed password, and hides it again.
    document.querySelectorAll('.password-toggle').forEach(toggle => {
        toggle.addEventListener('click', () => {
            const field = toggle.parentElement.querySelector('input');
            const hidden = field.type === 'password';

            field.type = hidden ? 'text' : 'password';
            toggle.textContent = hidden ? toggle.dataset.hide : toggle.dataset.show;
        });
    });

    // 7. Register page: while typing, a message says that the two passwords are different.
    //    The server checks it again when the form is sent.
    const password = document.getElementById('Password');
    const confirmPassword = document.getElementById('ConfirmPassword');
    const passwordsDiffer = document.getElementById('passwordsDiffer');

    if (password && confirmPassword && passwordsDiffer) {
        function comparePasswords() {
            passwordsDiffer.hidden = confirmPassword.value === '' || confirmPassword.value === password.value;
        }

        password.addEventListener('input', comparePasswords);
        confirmPassword.addEventListener('input', comparePasswords);
    }

    // 8. Register page: a green V appears in a field as soon as its content follows the rules,
    //    and a red mark while it does not. An empty field has no mark.
    //    These are the same rules as in RegisterViewModel. The server checks everything again.
    const registerForm = document.getElementById('registerForm');

    if (registerForm) {
        const rules = {
            FullName: value => /^[\p{L}0-9]{2,20}$/u.test(value.trim()),
            Email: value => /^[A-Za-z0-9._%+\-]+@[A-Za-z0-9\-]+(\.[A-Za-z0-9\-]+)*\.[A-Za-z]{2,}$/.test(value.trim()),
            Password: value => value.length >= 8 && /[a-z]/.test(value) && /[A-Z]/.test(value) && /\d/.test(value),
            ConfirmPassword: value => value !== '' && value === password.value && rules.Password(value)
        };

        function mark(field, correct) {
            field.classList.toggle('is-valid', correct);
            field.classList.toggle('is-invalid', !correct && field.value !== '');
        }

        // Only the server knows whether a user name or an email is already taken.
        // The page asks it in the background; "taken" turns the field red and shows the message under it.
        async function askIfTaken(field) {
            const value = field.value.trim();
            const message = document.getElementById(field.id + 'Taken');

            message.hidden = true;

            if (!rules[field.id](value)) {
                return;
            }

            const response = await fetch('/Account/IsTaken?field=' + field.id + '&value=' + encodeURIComponent(value));
            const taken = await response.json();

            // The answer counts only when the field still holds the value that was asked about
            if (field.value.trim() === value) {
                message.hidden = !taken;
                mark(field, !taken);
            }
        }

        function markFields() {
            for (const name in rules) {
                const field = document.getElementById(name);
                mark(field, rules[name](field.value));
            }
        }

        registerForm.addEventListener('input', event => {
            markFields();

            if (event.target.id === 'FullName' || event.target.id === 'Email') {
                askIfTaken(event.target);
            }
        });

        // The page may come back from the server with the fields already filled
        markFields();
        askIfTaken(document.getElementById('FullName'));
        askIfTaken(document.getElementById('Email'));
    }

    // 12. Register page: the strength of the password.
    //     Each of the four rules gets a V when it is met. All four = "Medium";
    //     with 12 characters or more, or with a sign such as ! or #, it is "Strong".
    const strength = document.getElementById('passwordStrength');

    if (strength && password) {
        function showStrength() {
            const value = password.value;
            const met = {
                length: value.length >= 8,
                capital: /[A-Z]/.test(value),
                small: /[a-z]/.test(value),
                digit: /\d/.test(value)
            };

            let count = 0;

            document.querySelectorAll('.password-rules li').forEach(line => {
                line.classList.toggle('met', met[line.dataset.rule]);
                count += met[line.dataset.rule] ? 1 : 0;
            });

            let level = 'weak';

            if (count === 4) {
                level = value.length >= 12 || /[^A-Za-z0-9]/.test(value) ? 'strong' : 'medium';
            }

            strength.hidden = value === '';
            strength.className = 'password-strength ' + level;
            strength.querySelector('.password-strength-word').textContent = strength.dataset[level];
        }

        password.addEventListener('input', showStrength);
        showStrength();
    }

    // 9. A success message pops up, stays for 4 seconds and disappears. The X closes it at once.
    const popupMessage = document.getElementById('popupMessage');

    if (popupMessage) {
        function closePopupMessage() {
            popupMessage.remove();
        }

        setTimeout(closePopupMessage, 4000);

        // "Back" in the browser can bring the page back exactly as it was left: the message is not shown again
        window.addEventListener('pageshow', event => {
            if (event.persisted) {
                closePopupMessage();
            }
        });
        document.getElementById('popupMessageClose').addEventListener('click', closePopupMessage);
    }

    // 11. The welcome celebration of a new customer: pieces of coloured paper fall over the page.
    const celebration = document.getElementById('celebration');

    if (celebration) {
        const colours = ['#3a35e8', '#ffd53d', '#e5484d', '#18794e', '#f76b15', '#8e4ec6'];
        const quiet = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

        // 140 small pieces, each with its own place, colour, size, speed and delay
        for (let i = 0; i < 140 && !quiet; i++) {
            const piece = document.createElement('span');

            piece.className = 'confetti';
            piece.style.left = Math.random() * 100 + '%';
            piece.style.background = colours[i % colours.length];
            piece.style.width = 6 + Math.random() * 8 + 'px';
            piece.style.height = 10 + Math.random() * 10 + 'px';
            piece.style.animationDuration = 2.5 + Math.random() * 2.5 + 's';
            piece.style.animationDelay = Math.random() * 1.5 + 's';
            celebration.append(piece);
        }

        function closeCelebration() {
            celebration.remove();
        }

        document.getElementById('celebrationClose').addEventListener('click', closeCelebration);
        document.getElementById('celebrationClose').focus();

        // "Back" in the browser does not show the celebration again
        window.addEventListener('pageshow', event => {
            if (event.persisted) {
                closeCelebration();
            }
        });
    }

    // 10. Checkout: after the first click the button is disabled, so a double click sends one request.
    //    This is only for comfort. The real protection is on the server (the unique checkout identifier).
    const paymentForm = document.getElementById('paymentForm');

    if (paymentForm) {
        const cardNumber = document.getElementById('CardNumber');
        const cardHolder = document.getElementById('CardHolder');
        const expiryMonth = document.getElementById('ExpiryMonth');
        const expiryYear = document.getElementById('ExpiryYear');
        const securityCode = document.getElementById('SecurityCode');
        const cardPicture = document.getElementById('cardPicture');

        // The picture of the card shows what is typed. Missing digits are shown as dots.
        function drawCard() {
            const digits = cardNumber.value.replace(/\D/g, '').padEnd(16, '•');

            document.getElementById('cardPictureNumber').textContent = digits.match(/.{4}/g).join(' ');
            document.getElementById('cardPictureName').textContent = cardHolder.value;

            // The chosen month and the last two digits of the chosen year: 08/29
            const month = expiryMonth.value ? expiryMonth.value.padStart(2, '0') : 'MM';
            const year = expiryYear.value ? expiryYear.value.slice(2) : 'YY';
            document.getElementById('cardPictureExpiry').textContent = month + '/' + year;

            // The security code is a secret, so the back of the card shows a dot for every digit
            document.getElementById('cardPictureCode').textContent = '•'.repeat(securityCode.value.length) || 'CVV';
        }

        // The ring around the CVV on the back of the card grows while the customer is in the security code field
        securityCode.addEventListener('focus', () => cardPicture.classList.add('card-picture-code-active'));
        securityCode.addEventListener('blur', () => cardPicture.classList.remove('card-picture-code-active'));

        // The card number is written in groups of four digits: 4242 4242 4242 4242
        cardNumber.addEventListener('input', () => {
            const digits = cardNumber.value.replace(/\D/g, '').slice(0, 16);
            cardNumber.value = (digits.match(/.{1,4}/g) || []).join(' ');
        });

        paymentForm.addEventListener('input', drawCard);
        drawCard();

        paymentForm.addEventListener('submit', () => {
            const button = document.getElementById('confirmPayment');
            button.disabled = true;
            button.textContent = button.dataset.busyText;   // "Processing...", in the language of the page
        });
    }

    // 15. The countdown of every discount on the page: "6 days and 03:12:45", one second less every second.
    const dealTimers = document.querySelectorAll('.deal-timer');

    if (dealTimers.length > 0) {
        const pad = number => String(number).padStart(2, '0');

        const drawDealTimers = () => {
            dealTimers.forEach(timer => {
                // The seconds from now to the end of the discount
                let seconds = Math.floor((new Date(timer.dataset.dealEnd) - new Date()) / 1000);
                const time = timer.querySelector('.deal-timer-time');

                if (seconds <= 0) {
                    timer.querySelector('.deal-timer-label').textContent = timer.dataset.ended;
                    time.textContent = '';
                    return;
                }

                const days = Math.floor(seconds / 86400);
                seconds -= days * 86400;
                const hours = Math.floor(seconds / 3600);
                const minutes = Math.floor((seconds % 3600) / 60);

                // data-day and data-days hold "day and " and "days and ", in the language of the page
                time.textContent = (days > 0 ? days + ' ' + (days === 1 ? timer.dataset.day : timer.dataset.days) : '')
                                 + pad(hours) + ':' + pad(minutes) + ':' + pad(seconds % 60);
            });
        };

        drawDealTimers();
        setInterval(drawDealTimers, 1000);
    }

    // 14. The clock in the header: the hour and the date are written again every second.
    const siteClock = document.getElementById('siteClock');

    if (siteClock) {
        const twoDigits = number => String(number).padStart(2, '0');
        const hebrew = document.documentElement.lang === 'he';

        const drawClock = () => {
            const now = new Date();

            siteClock.querySelector('.header-clock-time').textContent = twoDigits(now.getHours()) + ':' + twoDigits(now.getMinutes());
            // 28.12.2026 in Hebrew, Dec 28, 2026 in English: the same forms the server writes
            siteClock.querySelector('.header-clock-date').textContent = hebrew
                ? twoDigits(now.getDate()) + '.' + twoDigits(now.getMonth() + 1) + '.' + now.getFullYear()
                : now.toLocaleDateString('en-US', { month: 'short', day: 'numeric', year: 'numeric' });
        };

        drawClock();
        setInterval(drawClock, 1000);
    }

    // 13. Admin, product form: the sign inside the price fields follows the chosen currency.
    const priceCurrency = document.getElementById('PriceCurrency');

    if (priceCurrency) {
        priceCurrency.addEventListener('change', () => {
            document.querySelectorAll('[data-price-sign]').forEach(sign => {
                sign.textContent = priceCurrency.value === 'ILS' ? '₪' : '$';
            });
        });
    }
});
