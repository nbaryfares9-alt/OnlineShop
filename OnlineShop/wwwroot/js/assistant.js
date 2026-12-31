// The AI shopping assistant: the round button and the chat.
//
// The browser talks ONLY to our own MVC server (POST /Assistant/Ask, JSON).
// The server is the one that calls the external AI API. The API key is never in this file.
document.addEventListener('DOMContentLoaded', () => {
    const button = document.getElementById('assistantButton');
    const panel = document.getElementById('assistantPanel');
    const closeButton = document.getElementById('assistantClose');
    const messages = document.getElementById('assistantMessages');
    const form = document.getElementById('assistantForm');
    const input = document.getElementById('assistantInput');
    const sendButton = document.getElementById('assistantSend');
    const token = form.querySelector('input[name="__RequestVerificationToken"]').value;


    // ---------- Part 1: opening, closing and dragging the button ----------

    function openPanel() {
        panel.hidden = false;
        button.setAttribute('aria-expanded', 'true');
        input.focus();
    }

    function closePanel() {
        panel.hidden = true;
        button.setAttribute('aria-expanded', 'false');
        button.focus();
    }

    // A button anywhere on a page with the attribute data-open-assistant also opens the chat
    document.querySelectorAll('[data-open-assistant]').forEach(opener => {
        opener.addEventListener('click', openPanel);
    });

    closeButton.addEventListener('click', closePanel);

    // The Escape key closes the chat
    document.addEventListener('keydown', event => {
        if (event.key === 'Escape' && !panel.hidden) {
            closePanel();
        }
    });

    // Dragging. The button follows the mouse (or the finger) while it is held down.
    let dragging = false;
    let moved = false;
    let offsetX = 0;
    let offsetY = 0;

    button.addEventListener('pointerdown', event => {
        dragging = true;
        moved = false;
        offsetX = event.clientX - button.offsetLeft;
        offsetY = event.clientY - button.offsetTop;
        button.setPointerCapture(event.pointerId);   // the button keeps getting the movement events
    });

    button.addEventListener('pointermove', event => {
        if (!dragging) return;

        // The button stays inside the window
        const left = Math.min(Math.max(event.clientX - offsetX, 0), window.innerWidth - button.offsetWidth);
        const top = Math.min(Math.max(event.clientY - offsetY, 0), window.innerHeight - button.offsetHeight);

        // A movement of a few pixels is still a click, not a drag
        if (Math.abs(left - button.offsetLeft) > 3 || Math.abs(top - button.offsetTop) > 3) {
            moved = true;
            button.classList.add('dragging');
        }

        if (moved) {
            button.style.left = left + 'px';
            button.style.top = top + 'px';
            button.style.right = 'auto';
            button.style.bottom = 'auto';
        }
    });

    button.addEventListener('pointerup', () => {
        dragging = false;
        button.classList.remove('dragging');
    });

    // A click opens or closes the chat. The click that ends a drag does nothing.
    button.addEventListener('click', () => {
        if (moved) {
            moved = false;
            return;
        }

        if (panel.hidden) {
            openPanel();
        } else {
            closePanel();
        }
    });


    // ---------- Part 2: drawing the messages ----------

    // Creates an element. The text is set with textContent, so it is always shown as text and never run as HTML.
    function element(tag, className, text) {
        const node = document.createElement(tag);
        if (className) node.className = className;
        if (text !== undefined) {
            node.textContent = text;
            node.dir = 'auto';   // English is written from left to right and Hebrew from right to left
        }
        return node;
    }

    // One product of an answer. Every value was read from the database by the server.
    function buildProduct(product) {
        const card = element('div', 'chat-product');

        const image = element('img');
        image.src = product.imageUrl;
        image.alt = '';
        card.appendChild(image);

        const body = element('div');

        const name = element('a', 'chat-product-name', product.name);
        name.href = '/Products/Details/' + product.id;
        body.appendChild(name);

        const price = element('div', 'chat-product-price');
        price.appendChild(element('span', product.originalPrice ? 'price-now price-sale' : 'price-now', product.price));
        if (product.originalPrice) {
            price.appendChild(element('span', 'price-old', product.originalPrice));
        }
        body.appendChild(price);

        // "You save $30.00": written by the server, only for a product with a discount
        if (product.saving) {
            body.appendChild(element('div', 'chat-product-saving', product.saving));
        }

        body.appendChild(product.stockQuantity > 0
            ? element('div', 'stock stock-in', panel.dataset.inStock + ' ' + product.stockQuantity)
            : element('div', 'stock stock-out', panel.dataset.outOfStock));

        const specifications = element('ul', 'chat-product-specs');
        product.specifications.forEach(line => specifications.appendChild(element('li', null, line)));
        body.appendChild(specifications);

        card.appendChild(body);
        return card;
    }

    // The table that compares two products
    function buildComparison(comparison) {
        const table = element('table', 'table table-sm chat-comparison');

        const headRow = element('tr');
        headRow.appendChild(element('td'));
        comparison.productNames.forEach(name => {
            const cell = element('th', null, name);
            cell.scope = 'col';
            headRow.appendChild(cell);
        });
        const head = element('thead');
        head.appendChild(headRow);
        table.appendChild(head);

        const body = element('tbody');
        comparison.rows.forEach(row => {
            const tableRow = element('tr');
            const rowName = element('th', null, row.name);
            rowName.scope = 'row';
            tableRow.appendChild(rowName);
            row.values.forEach(value => tableRow.appendChild(element('td', null, value)));
            body.appendChild(tableRow);
        });
        table.appendChild(body);

        return table;
    }

    // kind is "user", "assistant" or "error"
    function showMessage(kind, text, products, comparison) {
        const bubble = element('div', 'chat-message chat-' + kind, text);

        if (comparison) {
            bubble.appendChild(buildComparison(comparison));
        }

        if (products) {
            products.forEach(product => bubble.appendChild(buildProduct(product)));
        }

        messages.appendChild(bubble);
        messages.scrollTop = messages.scrollHeight;
        return bubble;
    }


    // ---------- Part 3: asking the server ----------

    async function ask(question) {
        showMessage('user', question);

        // While the server is working the form is disabled
        const waiting = showMessage('assistant', panel.dataset.thinking);
        input.disabled = true;
        sendButton.disabled = true;

        try {
            const response = await fetch('/Assistant/Ask', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': token
                },
                body: JSON.stringify({ question: question })
            });

            const data = await response.json();
            waiting.remove();

            if (response.ok) {
                showMessage('assistant', data.answer, data.products, data.comparison);
            } else {
                // Status codes 400, 429, 502, 503 and 504: only the chat shows the error, the shop keeps working
                showMessage('error', data.error);
            }
        } catch (error) {
            // The request did not reach our server, or the answer was not JSON
            waiting.remove();
            showMessage('error', panel.dataset.unreachable);
        }

        input.disabled = false;
        sendButton.disabled = false;
        input.focus();
    }

    form.addEventListener('submit', event => {
        event.preventDefault();   // the page is not reloaded: the question is sent in the background

        const question = input.value.trim();
        if (question.length === 0) return;

        input.value = '';
        ask(question);
    });
});
