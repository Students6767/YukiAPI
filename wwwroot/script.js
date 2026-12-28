const form = document.getElementById("reviewForm");
const statusText = document.getElementById("status");
const resultSection = document.getElementById("result");

form.addEventListener("submit", async (event) => {
    event.preventDefault();

    statusText.textContent = "Проверяю код...";
    resultSection.hidden = true;

    try {
        const response = await fetch("/api/reviews/analyze", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                language: document.getElementById("language").value,
                code: document.getElementById("code").value,
                errorText: document.getElementById("errorText").value
            })
        });

        const responseText = await response.text();

        if (!response.ok) {
            throw new Error(`Ошибка ${response.status}: ${responseText}`);
        }

        const result = JSON.parse(responseText);

        document.getElementById("cause").textContent = result.cause;
        document.getElementById("fixedCode").textContent = result.fixedCode;
        document.getElementById("severity").textContent = result.severity;

        resultSection.hidden = false;
        statusText.textContent = "";
    } catch (error) {
        statusText.textContent = error.message;
    }
});
async function loadHistory() {
    const historyList = document.getElementById("historyList");

    try {
        const response = await fetch("/api/reviews");

        if (!response.ok) {
            throw new Error("Не удалось загрузить историю");
        }

        const reviews = await response.json();
        historyList.replaceChildren();

        for (const review of reviews) {
            const item = document.createElement("li");
            const button = document.createElement("button");

            button.type = "button";
            button.textContent =
                `${review.language} — ${review.errorText || "Без текста ошибки"}`;

            button.addEventListener("click", () => {
                document.getElementById("language").value = review.language;
                document.getElementById("code").value = review.code;
                document.getElementById("errorText").value = review.errorText;

                document.getElementById("cause").textContent = review.cause || "";
                document.getElementById("fixedCode").textContent =
                    review.fixedCode || "";
                document.getElementById("severity").textContent =
                    review.severity ?? "";

                document.getElementById("result").hidden = false;
                document.getElementById("status").textContent = "";
            });

            item.appendChild(button);
            historyList.appendChild(item);
        }
    } catch (error) {
        historyList.textContent = error.message;
    }
}
loadHistory();