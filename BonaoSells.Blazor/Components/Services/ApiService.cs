// Service to call the BonaoSells API from Blazor
using System.Net.Http.Json;
using BonaoSells.Application.DTOs;

namespace BonaoSells.Blazor.Components.Services;

public class ApiService
{
    private readonly HttpClient _http;
    private const string Base = "api";

    public ApiService(HttpClient http) => _http = http;

    // ── Categorías ──────────────────────────────────────────────
    public Task<List<CategoriaDto>?> GetCategoriasAsync() =>
        _http.GetFromJsonAsync<List<CategoriaDto>>($"{Base}/Categorias");

    public Task<CategoriaDto?> GetCategoriaAsync(int id) =>
        _http.GetFromJsonAsync<CategoriaDto>($"{Base}/Categorias/{id}");

    public Task<HttpResponseMessage> CreateCategoriaAsync(CategoriaDto dto) =>
        _http.PostAsJsonAsync($"{Base}/Categorias", dto);

    public Task<HttpResponseMessage> UpdateCategoriaAsync(int id, CategoriaDto dto) =>
        _http.PutAsJsonAsync($"{Base}/Categorias/{id}", dto);

    public Task<HttpResponseMessage> DeleteCategoriaAsync(int id) =>
        _http.DeleteAsync($"{Base}/Categorias/{id}");

    // ── Productos ────────────────────────────────────────────────
    public Task<List<ProductoDto>?> GetProductosAsync() =>
        _http.GetFromJsonAsync<List<ProductoDto>>($"{Base}/Productos");

    public Task<ProductoDto?> GetProductoAsync(int id) =>
        _http.GetFromJsonAsync<ProductoDto>($"{Base}/Productos/{id}");

    public Task<HttpResponseMessage> CreateProductoAsync(ProductoDto dto) =>
        _http.PostAsJsonAsync($"{Base}/Productos", dto);

    public Task<HttpResponseMessage> UpdateProductoAsync(int id, ProductoDto dto) =>
        _http.PutAsJsonAsync($"{Base}/Productos/{id}", dto);

    public Task<HttpResponseMessage> DeleteProductoAsync(int id) =>
        _http.DeleteAsync($"{Base}/Productos/{id}");

    // ── Clientes ─────────────────────────────────────────────────
    public Task<List<ClienteDto>?> GetClientesAsync() =>
        _http.GetFromJsonAsync<List<ClienteDto>>($"{Base}/Clientes");

    public Task<ClienteDto?> GetClienteAsync(int id) =>
        _http.GetFromJsonAsync<ClienteDto>($"{Base}/Clientes/{id}");

    public Task<HttpResponseMessage> CreateClienteAsync(ClienteDto dto) =>
        _http.PostAsJsonAsync($"{Base}/Clientes", dto);

    public Task<HttpResponseMessage> UpdateClienteAsync(int id, ClienteDto dto) =>
        _http.PutAsJsonAsync($"{Base}/Clientes/{id}", dto);

    public Task<HttpResponseMessage> DeleteClienteAsync(int id) =>
        _http.DeleteAsync($"{Base}/Clientes/{id}");

    // ── Empleados ────────────────────────────────────────────────
    public Task<List<EmpleadoDto>?> GetEmpleadosAsync() =>
        _http.GetFromJsonAsync<List<EmpleadoDto>>($"{Base}/Empleados");

    public Task<EmpleadoDto?> GetEmpleadoAsync(int id) =>
        _http.GetFromJsonAsync<EmpleadoDto>($"{Base}/Empleados/{id}");

    public Task<HttpResponseMessage> CreateEmpleadoAsync(EmpleadoDto dto) =>
        _http.PostAsJsonAsync($"{Base}/Empleados", dto);

    public Task<HttpResponseMessage> UpdateEmpleadoAsync(int id, EmpleadoDto dto) =>
        _http.PutAsJsonAsync($"{Base}/Empleados/{id}", dto);

    public Task<HttpResponseMessage> DeleteEmpleadoAsync(int id) =>
        _http.DeleteAsync($"{Base}/Empleados/{id}");

    // ── Marcas ───────────────────────────────────────────────────
    public Task<List<MarcaDto>?> GetMarcasAsync() =>
        _http.GetFromJsonAsync<List<MarcaDto>>($"{Base}/Marcas");

    public Task<MarcaDto?> GetMarcaAsync(int id) =>
        _http.GetFromJsonAsync<MarcaDto>($"{Base}/Marcas/{id}");

    public Task<HttpResponseMessage> CreateMarcaAsync(MarcaDto dto) =>
        _http.PostAsJsonAsync($"{Base}/Marcas", dto);

    public Task<HttpResponseMessage> UpdateMarcaAsync(int id, MarcaDto dto) =>
        _http.PutAsJsonAsync($"{Base}/Marcas/{id}", dto);

    public Task<HttpResponseMessage> DeleteMarcaAsync(int id) =>
        _http.DeleteAsync($"{Base}/Marcas/{id}");

    // ── Proveedores ──────────────────────────────────────────────
    public Task<List<ProveedorDto>?> GetProveedoresAsync() =>
        _http.GetFromJsonAsync<List<ProveedorDto>>($"{Base}/Proveedores");

    public Task<ProveedorDto?> GetProveedorAsync(int id) =>
        _http.GetFromJsonAsync<ProveedorDto>($"{Base}/Proveedores/{id}");

    public Task<HttpResponseMessage> CreateProveedorAsync(ProveedorDto dto) =>
        _http.PostAsJsonAsync($"{Base}/Proveedores", dto);

    public Task<HttpResponseMessage> UpdateProveedorAsync(int id, ProveedorDto dto) =>
        _http.PutAsJsonAsync($"{Base}/Proveedores/{id}", dto);

    public Task<HttpResponseMessage> DeleteProveedorAsync(int id) =>
        _http.DeleteAsync($"{Base}/Proveedores/{id}");

    // ── Ventas ───────────────────────────────────────────────────
    public Task<List<VentaDto>?> GetVentasAsync() =>
        _http.GetFromJsonAsync<List<VentaDto>>($"{Base}/Ventas");

    public Task<VentaDto?> GetVentaAsync(int id) =>
        _http.GetFromJsonAsync<VentaDto>($"{Base}/Ventas/{id}");

    public Task<HttpResponseMessage> CreateVentaAsync(VentaDto dto) =>
        _http.PostAsJsonAsync($"{Base}/Ventas", dto);

    public Task<HttpResponseMessage> UpdateVentaAsync(int id, VentaDto dto) =>
        _http.PutAsJsonAsync($"{Base}/Ventas/{id}", dto);

    public Task<HttpResponseMessage> DeleteVentaAsync(int id) =>
        _http.DeleteAsync($"{Base}/Ventas/{id}");

    // ── VentaDetalles ────────────────────────────────────────────
    public Task<List<VentaDetalleDto>?> GetVentaDetallesAsync() =>
        _http.GetFromJsonAsync<List<VentaDetalleDto>>($"{Base}/VentaDetalles");

    public Task<HttpResponseMessage> CreateVentaDetalleAsync(VentaDetalleDto dto) =>
        _http.PostAsJsonAsync($"{Base}/VentaDetalles", dto);

    public Task<HttpResponseMessage> DeleteVentaDetalleAsync(int id) =>
        _http.DeleteAsync($"{Base}/VentaDetalles/{id}");

    // ── Compras ──────────────────────────────────────────────────
    public Task<List<CompraDto>?> GetComprasAsync() =>
        _http.GetFromJsonAsync<List<CompraDto>>($"{Base}/Compras");

    public Task<CompraDto?> GetCompraAsync(int id) =>
        _http.GetFromJsonAsync<CompraDto>($"{Base}/Compras/{id}");

    public Task<HttpResponseMessage> CreateCompraAsync(CompraDto dto) =>
        _http.PostAsJsonAsync($"{Base}/Compras", dto);

    public Task<HttpResponseMessage> UpdateCompraAsync(int id, CompraDto dto) =>
        _http.PutAsJsonAsync($"{Base}/Compras/{id}", dto);

    public Task<HttpResponseMessage> DeleteCompraAsync(int id) =>
        _http.DeleteAsync($"{Base}/Compras/{id}");

    // ── MetodosPago ──────────────────────────────────────────────
    public Task<List<MetodoPagoDto>?> GetMetodosPagoAsync() =>
        _http.GetFromJsonAsync<List<MetodoPagoDto>>($"{Base}/MetodoPagos");

    // ── Ciudades ─────────────────────────────────────────────────
    public Task<List<CiudadDto>?> GetCiudadesAsync() =>
        _http.GetFromJsonAsync<List<CiudadDto>>($"{Base}/Ciudades");
}
