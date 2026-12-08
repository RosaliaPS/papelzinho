document.addEventListener("DOMContentLoaded", () => {

    const campos = document.querySelectorAll(
        ".auth-card input[type='password']"
    );

    campos.forEach(campo => {

        const grupo = document.createElement("div");
        grupo.className = "auth-password";

        campo.parentNode.insertBefore(grupo, campo);
        grupo.appendChild(campo);

        const botao = document.createElement("button");

        botao.type = "button";
        botao.className = "auth-password-toggle";
        botao.textContent = "Mostrar";

        botao.setAttribute("aria-label", "Mostrar senha");
        botao.setAttribute("aria-pressed", "false");

        botao.addEventListener("click", () => {

            const visivel = campo.type === "password";

            campo.type = visivel ? "text" : "password";

            botao.textContent = visivel
                ? "Ocultar"
                : "Mostrar";

            botao.setAttribute(
                "aria-label",
                visivel ? "Ocultar senha" : "Mostrar senha"
            );

            botao.setAttribute(
                "aria-pressed",
                String(visivel)
            );
        });

        grupo.appendChild(botao);
    });
});
document.addEventListener("DOMContentLoaded", () => {

    const senha = document.getElementById("Input_Password");
    const progresso = document.getElementById("senha-progresso");
    const status = document.getElementById("senha-status");

    if (!senha || !progresso || !status) {
        return;
    }

    function atualizarRequisitos() {

        const valor = senha.value;

        const requisitos = {
            "req-tamanho": valor.length >= 8,
            "req-maiuscula": /[A-Z]/.test(valor),
            "req-minuscula": /[a-z]/.test(valor),
            "req-numero": /[0-9]/.test(valor),
            "req-especial": /[^a-zA-Z0-9]/.test(valor)
        };

        let atendidos = 0;

        Object.entries(requisitos).forEach(([id, valido]) => {

            const elemento = document.getElementById(id);

            if (elemento) {
                elemento.classList.toggle("atendido", valido);
            }

            if (valido) {
                atendidos++;
            }
        });

        progresso.style.width = `${atendidos * 20}%`;

        status.textContent = atendidos === 5
            ? "Todos os requisitos foram atendidos!"
            : `${atendidos} de 5 requisitos atendidos.`;
    }

    senha.addEventListener("input", atualizarRequisitos);

    atualizarRequisitos();
});