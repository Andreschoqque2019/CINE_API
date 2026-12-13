namespace API_CINE.Dtos;

// QUIEN HACE LA PETICION : SALE DEL TOKEN, LO ARMA EL CONTROLLER Y LO USA EL SERVICIO
public record UsuarioActual(string Id, bool EsAdmin);
