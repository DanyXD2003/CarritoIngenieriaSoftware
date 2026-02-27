(() => {
  const products = [
    {
      id: "p1",
      name: "Mouse Inalambrico",
      description: "Mouse ergonomico para productividad diaria.",
      price: 24.99
    },
    {
      id: "p2",
      name: "Teclado Mecanico",
      description: "Teclado compacto con switches tactiles.",
      price: 59.5
    },
    {
      id: "p3",
      name: "Audifonos Bluetooth",
      description: "Audio claro para trabajo y estudio.",
      price: 42.0
    },
    {
      id: "p4",
      name: "Webcam HD",
      description: "Video 1080p para reuniones virtuales.",
      price: 34.75
    }
  ];

  const cart = new Map();

  const productGrid = document.getElementById("product-grid");
  const cartItems = document.getElementById("cart-items");
  const subtotalAmount = document.getElementById("subtotal-amount");
  const totalAmount = document.getElementById("total-amount");
  const clearCartButton = document.getElementById("clear-cart-btn");

  const formatCurrency = (value) => `$${value.toFixed(2)}`;

  const computeSubtotal = () => {
    let subtotal = 0;
    for (const item of cart.values()) {
      subtotal += item.price * item.quantity;
    }

    return subtotal;
  };

  const renderProducts = () => {
    if (!productGrid) {
      return;
    }

    productGrid.innerHTML = products
      .map(
        (product) => `
          <article class="product-card">
            <div class="product-visual" aria-hidden="true"></div>
            <h3 class="product-title">${product.name}</h3>
            <p class="product-description">${product.description}</p>
            <div class="product-footer">
              <span class="price">${formatCurrency(product.price)}</span>
              <button class="btn btn-primary" type="button" data-add-product="${product.id}">
                Agregar al carrito
              </button>
            </div>
          </article>
        `
      )
      .join("");
  };

  const renderCart = () => {
    if (!cartItems || !subtotalAmount || !totalAmount) {
      return;
    }

    if (cart.size === 0) {
      cartItems.innerHTML = '<p class="empty-state">Tu carrito esta vacio.</p>';
    } else {
      cartItems.innerHTML = Array.from(cart.values())
        .map(
          (item) => `
            <article class="cart-item">
              <div class="cart-item-header">
                <h3 class="cart-item-title">${item.name}</h3>
                <button class="btn btn-remove" type="button" data-remove-product="${item.id}">
                  Quitar
                </button>
              </div>
              <p class="cart-item-meta">Cantidad: ${item.quantity}</p>
              <p class="cart-item-meta">Precio unitario: ${formatCurrency(item.price)}</p>
              <p class="cart-item-meta">Subtotal: ${formatCurrency(item.price * item.quantity)}</p>
            </article>
          `
        )
        .join("");
    }

    const subtotal = computeSubtotal();
    subtotalAmount.textContent = formatCurrency(subtotal);
    totalAmount.textContent = formatCurrency(subtotal);
  };

  const addToCart = (productId) => {
    const product = products.find((candidate) => candidate.id === productId);
    if (!product) {
      return;
    }

    const existing = cart.get(productId);
    if (existing) {
      existing.quantity += 1;
      cart.set(productId, existing);
    } else {
      cart.set(productId, {
        ...product,
        quantity: 1
      });
    }

    renderCart();
  };

  const removeFromCart = (productId) => {
    cart.delete(productId);
    renderCart();
  };

  const clearCart = () => {
    cart.clear();
    renderCart();
  };

  const bindEvents = () => {
    document.addEventListener("click", (event) => {
      const target = event.target;
      if (!(target instanceof HTMLElement)) {
        return;
      }

      const addId = target.dataset.addProduct;
      if (addId) {
        addToCart(addId);
        return;
      }

      const removeId = target.dataset.removeProduct;
      if (removeId) {
        removeFromCart(removeId);
      }
    });

    if (clearCartButton) {
      clearCartButton.addEventListener("click", clearCart);
    }
  };

  document.addEventListener("DOMContentLoaded", () => {
    renderProducts();
    renderCart();
    bindEvents();
  });
})();
