// =========================================================
// Restaurant POS — Menu Screen JavaScript
// Handles: veg/non-veg filter, category filter, adding items
// to the cart, quantity +/-, and live subtotal/tax/total.
//
// This is all in-memory (a plain JS object) since there's no
// backend yet. Once "Place Order" is wired to a real endpoint,
// this same cart object is what gets sent to the server.
// =========================================================

document.addEventListener('DOMContentLoaded', function () {

    const TAX_RATE = 0.05;

    // cart = { "Veg Spring Rolls": { price: 180, qty: 2 }, ... }
    const cart = {};

    const menuGrid = document.getElementById('menuGrid');
    const cartItemsEl = document.getElementById('cartItems');
    const cartEmptyMsg = document.getElementById('cartEmptyMsg');
    const cartSubtotalEl = document.getElementById('cartSubtotal');
    const cartTaxEl = document.getElementById('cartTax');
    const cartGrandTotalEl = document.getElementById('cartGrandTotal');
    const placeOrderBtn = document.getElementById('placeOrderBtn');

    // ---------- Veg / Non-veg filter ----------
    const vegFilterBtns = document.querySelectorAll('.veg-filter-btn');
    let activeVegFilter = 'all';

    vegFilterBtns.forEach(function (btn) {
        btn.addEventListener('click', function () {
            vegFilterBtns.forEach(function (b) { b.classList.remove('active'); });
            btn.classList.add('active');
            activeVegFilter = btn.dataset.vegFilter;
            applyFilters();
        });
    });

    // ---------- Category filter ----------
    const categoryTabs = document.querySelectorAll('.category-tab');
    let activeCategory = 'all';

    categoryTabs.forEach(function (tab) {
        tab.addEventListener('click', function () {
            categoryTabs.forEach(function (t) { t.classList.remove('active'); });
            tab.classList.add('active');
            activeCategory = tab.dataset.category;
            applyFilters();
        });
    });

    function applyFilters() {
        const cards = document.querySelectorAll('.menu-item-card');
        cards.forEach(function (card) {
            const matchesVeg = activeVegFilter === 'all' || card.dataset.veg === activeVegFilter;
            const matchesCategory = activeCategory === 'all' || card.dataset.category === activeCategory;
            card.classList.toggle('hidden', !(matchesVeg && matchesCategory));
        });
    }

    // ---------- Add to cart ----------
    if (menuGrid) {
        menuGrid.addEventListener('click', function (e) {
            const btn = e.target.closest('.add-item-btn');
            if (!btn) return;

            const card = btn.closest('.menu-item-card');
            const name = card.dataset.name;
            const price = parseFloat(card.dataset.price);
            const veg = card.dataset.veg;

            if (cart[name]) {
                cart[name].qty += 1;
            } else {
                cart[name] = { price: price, qty: 1, veg: veg };
            }

            renderCart();
        });
    }

    // ---------- Cart quantity +/- and totals ----------
    function renderCart() {
        const names = Object.keys(cart);

        if (names.length === 0) {
            cartItemsEl.innerHTML = '';
            cartItemsEl.appendChild(cartEmptyMsg);
            placeOrderBtn.disabled = true;
            updateTotals();
            return;
        }

        cartItemsEl.innerHTML = '';

        names.forEach(function (name) {
            const item = cart[name];
            const row = document.createElement('div');
            row.className = 'cart-item-row';
            row.innerHTML = `
                <div class="cart-item-info">
                    <span class="veg-dot ${item.veg}"></span>
                    <div>
                        <span class="cart-item-name">${name}</span>
                        <span class="cart-item-price">₹${item.price} each</span>
                    </div>
                </div>
                <div class="qty-stepper">
                    <button class="qty-btn" data-action="decrease" data-name="${name}">−</button>
                    <span class="qty-value">${item.qty}</span>
                    <button class="qty-btn" data-action="increase" data-name="${name}">+</button>
                </div>
            `;
            cartItemsEl.appendChild(row);
        });

        placeOrderBtn.disabled = false;
        updateTotals();
    }

    cartItemsEl.addEventListener('click', function (e) {
        const btn = e.target.closest('.qty-btn');
        if (!btn) return;

        const name = btn.dataset.name;
        if (!cart[name]) return;

        if (btn.dataset.action === 'increase') {
            cart[name].qty += 1;
        } else {
            cart[name].qty -= 1;
            if (cart[name].qty <= 0) {
                delete cart[name];
            }
        }

        renderCart();
    });

    function updateTotals() {
        let subtotal = 0;
        Object.values(cart).forEach(function (item) {
            subtotal += item.price * item.qty;
        });

        const tax = subtotal * TAX_RATE;
        const total = subtotal + tax;

        cartSubtotalEl.textContent = '₹' + subtotal.toFixed(0);
        cartTaxEl.textContent = '₹' + tax.toFixed(0);
        cartGrandTotalEl.textContent = '₹' + total.toFixed(0);
    }

    // ---------- Place Order ----------
    // Context (order type, table, customer details, or orderId when adding
    // items to an open order) arrives in the query string from earlier steps.
    if (placeOrderBtn) {
        placeOrderBtn.addEventListener('click', function () {
            const p = new URLSearchParams(window.location.search);
            const body = {
                orderId: p.get('orderId'),
                orderType: p.get('orderType') || 'dinein',
                table: p.get('table'),
                customerName: p.get('customerName'),
                customerPhone: p.get('customerPhone'),
                address: p.get('address'),
                riderName: p.get('riderName'),
                riderPhone: p.get('riderPhone'),
                items: Object.keys(cart).map(function (name) { return { name: name, qty: cart[name].qty }; })
            };
            placeOrderBtn.disabled = true;
            fetch('/OrderManagement/PlaceOrder', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(body)
            })
                .then(function (r) { return r.json(); })
                .then(function (d) {
                    if (d.ok) { window.location.href = d.redirect; }
                    else { alert(d.error || 'Could not place the order.'); placeOrderBtn.disabled = false; }
                })
                .catch(function () { alert('Network error. Please try again.'); placeOrderBtn.disabled = false; });
        });
    }
});
