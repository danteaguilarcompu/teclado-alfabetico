// Funciones JS mínimas de apoyo (el teclado y la lógica están en C# / Blazor):
// - teclado físico -> se avisa al componente Blazor (C#)
// - copiar al portapapeles
// - lectura en voz alta (Text-to-Speech del navegador)

window.tecladoFisico = {
    iniciar: function (dotNetRef) {
        if (window._tecladoFisicoIniciado) return;
        window._tecladoFisicoIniciado = true;

        // Evita que el botón pulsado con el ratón se reactive con ESPACIO/ENTER
        document.addEventListener('click', function (e) {
            const btn = e.target.closest && e.target.closest('button');
            if (btn) btn.blur();
        });

        document.addEventListener('keydown', function (e) {
            if (e.metaKey || e.ctrlKey || e.altKey) return;   // no interferir con atajos
            if (e.key === ' ') e.preventDefault();            // que no reactive botones
            dotNetRef.invokeMethodAsync('ProcesarTeclaFisica', e.key).catch(function () { });
        });
    }
};

window.copiarTexto = async function (texto) {
    await navigator.clipboard.writeText(texto);
};

window.leerTexto = function (texto) {
    if (!('speechSynthesis' in window)) throw new Error('Sin voz disponible');
    window.speechSynthesis.cancel();
    const voz = new SpeechSynthesisUtterance(texto);
    voz.lang = 'es-ES';
    voz.rate = 1.0;
    window.speechSynthesis.speak(voz);
};
