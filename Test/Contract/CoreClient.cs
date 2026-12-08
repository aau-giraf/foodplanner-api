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
    private const string DeleteClassroomPath = "legacy/foodplanner/api/Classrooms/Delete/"; // + {id}

    private const string CreateClassroomPath = "/legacy/foodplanner/api/Classrooms/Create/";

    // add a new method here when writing a new Pact test for an endpoint
    // replace the request type with the desired one. 
    public async Task<IEnumerable<Classroom>> GetAllClassroomsAsync()
    {
        var classrooms = await httpClient.GetFromJsonAsync<List<Classroom>>(GetAllClassroomsPath);
        return classrooms ?? [];
    }

    public async Task DeleteClassroomTestAsync(int id)
    {
        await httpClient.DeleteAsync(DeleteClassroomPath + id);
    }
    
    public async Task CreateClassroomTestAsync(string classroomName)
    {
        await httpClient.PostAsync(CreateClassroomPath + classroomName, null);
    }
}
