document.addEventListener("DOMContentLoaded", () => {

    const token = document.querySelector(
        'input[name="__RequestVerificationToken"]'
    )?.value;

    const cartMessage = document.getElementById("cartMessage");

    let isProcessing = false;

    // Hata mesajını göster
    function showError(message) {

        cartMessage.textContent = message;

        cartMessage.classList.remove("d-none");
    }

    // Ortak POST isteği
    async function sendRequest(url, data = {}) {

        if (isProcessing) return;

        isProcessing = true;

        cartMessage.classList.add("d-none");

        try {

            const formData = new FormData();

            formData.append(
                "__RequestVerificationToken",
                token
            );

            Object.entries(data).forEach(([key, value]) => {

                formData.append(key, value);

            });

            const response = await fetch(url, {
                method: "POST",
                body: formData
            });

            const result = await response.json();

            if (!response.ok || !result.isSuccess) {

                const message = result.errors?.length
                    ? result.errors.join(" ")
                    : result.message || "İşlem gerçekleştirilemedi.";

                showError(message);

                return;
            }

            window.location.reload();

        } catch (error) {

            console.error(error);

            showError(
                "Bir hata oluştu. Lütfen tekrar deneyiniz."
            );

        } finally {

            isProcessing = false;
        }
    }

    // Ürün adedini güncelle
    document.querySelectorAll(".js-update-quantity")
        .forEach(button => {

            button.addEventListener("click", async () => {

                await sendRequest(button.dataset.url, {

                    CartItemId: button.dataset.id,

                    Quantity: button.dataset.quantity

                });

            });

        });

    // Sepetten ürün sil
    document.querySelectorAll(".js-remove-item")
        .forEach(button => {

            button.addEventListener("click", async () => {

                await sendRequest(button.dataset.url, {

                    CartItemId: button.dataset.id

                });

            });

        });

    // Sepeti temizle
    const clearCartBtn = document.getElementById("clearCartBtn");

    if (clearCartBtn) {

        clearCartBtn.addEventListener("click", async () => {

            const confirmed = confirm(
                "Are you sure you want to clear your cart?"
            );

            if (!confirmed) return;

            await sendRequest(clearCartBtn.dataset.url);

        });
    }

    // Sipariş türünü değiştir
    const orderTypeInputs =
        document.querySelectorAll(".js-order-type");

    const initialOrderType =
        document.querySelector(".js-order-type:checked")?.value;

    orderTypeInputs.forEach(input => {

        input.addEventListener("change", async () => {

            if (!input.checked || isProcessing) return;

            await sendRequest(input.dataset.url, {

                OrderType: input.value

            });

            // İstek başarısızsa önceki seçime dön
            orderTypeInputs.forEach(radio => {

                radio.checked = radio.value === initialOrderType;

            });

        });

    });

});