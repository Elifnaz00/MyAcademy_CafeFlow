document.addEventListener("DOMContentLoaded", () => {

    const form = document.getElementById("customizeForm");

    if (!form) return;

    const quantityInput = document.getElementById("quantity");
    const quantityText = document.getElementById("quantityText");

    const unitPriceElement = document.getElementById("unitPrice");
    const totalPriceElement = document.getElementById("totalPrice");

    const decreaseButton = document.getElementById("decreaseQty");
    const increaseButton = document.getElementById("increaseQty");

    const addToCartBtn = document.getElementById("addToCartBtn");
    const cartMessage = document.getElementById("cartMessage");

    let quantity = 1;

    const formatMoney = value =>
        new Intl.NumberFormat("tr-TR", {
            style: "currency",
            currency: "TRY"
        }).format(value);

    // Fiyat hesaplama
    function calculatePrice() {

        const selectedSize = form.querySelector(
            'input[name="ProductSizeId"]:checked'
        );

        const sizePrice = Number(
            selectedSize?.dataset.price || 0
        );

        const selectedOptions = form.querySelectorAll(
            ".cf-option-input:checked"
        );

        let optionsTotal = 0;

        selectedOptions.forEach(option => {
            optionsTotal += Number(option.dataset.price || 0);
        });

        const unitPrice =
            basePrice + sizePrice + optionsTotal;

        const totalPrice = unitPrice * quantity;

        unitPriceElement.textContent = formatMoney(unitPrice);
        totalPriceElement.textContent = formatMoney(totalPrice);

        quantityInput.value = quantity;
        quantityText.textContent = quantity;

        decreaseButton.disabled = quantity <= 1;
        increaseButton.disabled = quantity >= 20;
    }

    form.addEventListener("change", calculatePrice);

    increaseButton.addEventListener("click", () => {

        if (quantity < 20) {
            quantity++;
            calculatePrice();
        }

    });

    decreaseButton.addEventListener("click", () => {

        if (quantity > 1) {
            quantity--;
            calculatePrice();
        }

    });

    // Baþarý veya hata mesajý
    function showMessage(message, isSuccess) {

        cartMessage.textContent = message;

        cartMessage.className = isSuccess
            ? "alert alert-success mt-3"
            : "alert alert-danger mt-3";
    }

    // Sepete ürün ekleme
    form.addEventListener("submit", async (event) => {

        event.preventDefault();

        if (addToCartBtn.disabled) return;

        const originalButtonContent = addToCartBtn.innerHTML;

        addToCartBtn.disabled = true;

        addToCartBtn.innerHTML = `
            <span class="spinner-border spinner-border-sm"></span>
            Adding...
        `;

        try {

            const formData = new FormData(form);

            // Tüm seçili ek malzemeleri tek listede topla
            formData.delete("ProductOptionIds");

            form.querySelectorAll(".cf-option-input:checked")
                .forEach(option => {

                    if (option.value) {
                        formData.append(
                            "ProductOptionIds",
                            option.value
                        );
                    }

                });

            const response = await fetch(form.action, {
                method: "POST",
                body: formData
            });

            if (!response.headers.get("content-type")
                ?.includes("application/json")) {

                throw new Error("Sunucudan geçersiz yanýt alýndý.");
            }

            const result = await response.json();

            if (!response.ok || !result.isSuccess) {

                const message = result.errors?.length
                    ? result.errors.join(" ")
                    : result.message || "Ürün sepete eklenemedi.";

                showMessage(message, false);

                return;
            }

            showMessage(
                result.message || "Ürün sepete eklendi.",
                true
            );

            // Navbar sepet sayacýný güncelle
            const cartCount = document.getElementById("cartCount");

            if (cartCount && result.data) {

                cartCount.textContent =
                    result.data.totalItemCount;
            }

        } catch (error) {

            console.error(error);

            showMessage(
                "Bir hata oluþtu. Lütfen tekrar deneyiniz.",
                false
            );

        } finally {

            addToCartBtn.disabled = false;
            addToCartBtn.innerHTML = originalButtonContent;
        }

    });

    calculatePrice();

});