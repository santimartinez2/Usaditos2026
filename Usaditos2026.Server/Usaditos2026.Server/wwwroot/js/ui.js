// Utilidades livianas de interfaz para Usaditos Hernando
window.usaditosUi = {
    scrollSuave: function (elementId) {
        const elemento = document.getElementById(elementId);
        if (!elemento) {
            return;
        }
        elemento.scrollIntoView({ behavior: "smooth", block: "start" });
    }
};
