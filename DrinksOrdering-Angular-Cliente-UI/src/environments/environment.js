"use strict";
exports.__esModule = true;
exports.environment = void 0;
exports.environment = {
    production: false,
    // Cambiar si tu API utiliza otro puerto. No agregar /api al final.
    apiUrl: 'https://localhost:57771/api',
    // Establecimiento de prueba. El QR real puede enviar ?establishmentId=ID.
    establishmentId: 1,
    currency: 'ARS',
    locale: 'es-AR'
};
