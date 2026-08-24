using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using ParkingHub.IntegrationTests.Infrastructure;

namespace ParkingHub.IntegrationTests.Community;

[Collection("Integration")]
public class DocumentosTests(ParkingHubWebApplicationFactory factory)
    : IntegrationTestBase(factory)
{
    private static MultipartFormDataContent BuildDocForm(string nombre = "Estatutos test", string tipo = "ESTATUTOS")
    {
        var form = new MultipartFormDataContent();
        form.Add(new StringContent(nombre), "nombre");
        form.Add(new StringContent(tipo), "tipo");
        form.Add(new StringContent("Descripción de prueba"), "descripcion");
        var fileContent = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes("Contenido PDF simulado para test"));
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        form.Add(fileContent, "fichero", "test.pdf");
        return form;
    }

    private async Task<string> UploadDocAsync(string adminToken)
    {
        var form = BuildDocForm();
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/documentos")
        {
            Content = form
        };
        req.Headers.Host = Host;
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        var resp = await Client.SendAsync(req);
        var body = await resp.Content.ReadAsStringAsync();
        var json = System.Text.Json.JsonSerializer.Deserialize<JsonElement>(body);
        return json.GetProperty("data").GetProperty("id").GetString()!;
    }

    [Fact]
    public async Task Admin_SubeDocumento_Returns201()
    {
        var token = await LoginSuperAdminAsync();
        var form = BuildDocForm();
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/documentos") { Content = form };
        req.Headers.Host = Host;
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var resp = await Client.SendAsync(req);
        Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
        var body = System.Text.Json.JsonSerializer.Deserialize<JsonElement>(await resp.Content.ReadAsStringAsync());
        Assert.True(body.GetProperty("success").GetBoolean());
    }

    [Fact]
    public async Task Propietario_DescargaVersionVigente_Returns200ConBytes()
    {
        var adminToken = await LoginSuperAdminAsync();
        var id = await UploadDocAsync(adminToken);

        var propToken = await CreateUserAndLoginAsync($"prop-doc-{Guid.NewGuid():N}@test.com", "Test123!", "PROPIETARIO");
        var req = new HttpRequestMessage(HttpMethod.Get, $"/api/v1/documentos/{id}/descargar");
        req.Headers.Host = Host;
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", propToken);

        var resp = await Client.SendAsync(req);
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var bytes = await resp.Content.ReadAsByteArrayAsync();
        Assert.True(bytes.Length > 0);
    }

    [Fact]
    public async Task Admin_SubeSegundaVersion_HistorialTieneDoversiones()
    {
        var adminToken = await LoginSuperAdminAsync();
        var id = await UploadDocAsync(adminToken);

        var form2 = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes("Segunda versión del documento"));
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        form2.Add(fileContent, "fichero", "test-v2.pdf");

        var req2 = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/documentos/{id}/versiones") { Content = form2 };
        req2.Headers.Host = Host;
        req2.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

        var resp2 = await Client.SendAsync(req2);
        Assert.Equal(HttpStatusCode.Created, resp2.StatusCode);

        var (status, histResp) = await SendWithStatusAsync(Req(HttpMethod.Get, $"/api/v1/documentos/{id}/versiones", token: adminToken));
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(2, histResp.GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Admin_EliminaDocumento_Returns204()
    {
        var adminToken = await LoginSuperAdminAsync();
        var id = await UploadDocAsync(adminToken);

        var (status, _) = await SendWithStatusAsync(Req(HttpMethod.Delete, $"/api/v1/documentos/{id}", token: adminToken));
        Assert.Equal(HttpStatusCode.NoContent, status);
    }

    [Fact]
    public async Task UsuarioAnonimo_NoAccedeADocumentos_Returns401()
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/api/v1/documentos");
        req.Headers.Host = Host;
        var resp = await Client.SendAsync(req);
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }
}
