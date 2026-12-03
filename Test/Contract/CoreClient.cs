using System.Net;
using System.Net.Http.Json;
using FoodplannerModels.Account;

namespace Test.Contract;
// this is a mock core client. Its purpose is to test the wrapper logic around a core-adapter endpoint. 
// The pact tests will always call the core-adapter endpoint via the mock server. This means that core is never actually called. 
// For now, a core client is not generated from the API spec, so this mock core client suffices. 
public class CoreClient(HttpClient httpClient)
{
    // add a new URI here when writing a new Pact test for an endpoint
    private const string GetAllClassroomsPath = "/legacy/foodplanner/api/Classrooms/GetAll";

    private const string RemoveParentFromChildPath = "/legacy/foodplanner/api/Children/RemoveParentFromChild/";

    private const string GetChildrenByParentTokenPath = "/legacy/foodplanner/api/Children/GetChildrenByParentToken";

    // add a new method here when writing a new Pact test for an endpoint
    // replace the request type with the desired one. 
    public async Task<IEnumerable<Classroom>> GetAllClassroomsAsync()
    {
        var classrooms = await httpClient.GetFromJsonAsync<List<Classroom>>(GetAllClassroomsPath);
        return classrooms ?? [];
    }

    public async Task<HttpStatusCode> RemoveParentFromChildAsync(int childId, int userId)
    {
        using HttpResponseMessage response = await httpClient.DeleteAsync($"{RemoveParentFromChildPath}{childId}/parents/{userId}");
        return response.StatusCode;
    }

    public async Task<List<ChildrenDTO>> GetChildrenByParentTokenAsync(string token)
    {
        using HttpRequestMessage request = new(HttpMethod.Get, GetChildrenByParentTokenPath);
        request.Headers.Add("Authorization", token);

        using HttpResponseMessage response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<ChildrenDTO>>() ?? [];
    }
}
