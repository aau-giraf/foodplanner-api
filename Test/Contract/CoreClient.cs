using System.Net;
using System.Net.Http.Json;
using FoodplannerModels.Account;
using Microsoft.AspNetCore.Mvc;

namespace Test.Contract;
// this is a mock core client. Its purpose is to test the wrapper logic around a core-adapter endpoint. 
// The pact tests will always call the core-adapter endpoint via the mock server. This means that core is never actually called. 
// For now, a core client is not generated from the API spec, so this mock core client suffices. 
public class CoreClient(HttpClient httpClient)
{
    // add a new URI here when writing a new Pact test for an endpoint
    private const string GetAllClassroomsPath = "/legacy/foodplanner/api/Classrooms/GetAll";
    private const string UpdateUserByIdPath = "/legacy/foodplanner/api/admin/UpdateUser/"; // + {id}
    private const string DeleteClassroomPath = "legacy/foodplanner/api/Classrooms/Delete/"; // + {id}

    private const string CreateClassroomPath = "/legacy/foodplanner/api/Classrooms/Create/";

    private const string GetUserByIdPath = "/legacy/foodplanner/api/Admin/Get/";

    private const string DeleteUserByIdPath = "/legacy/foodplanner/api/Admin/Delete/";

    private const string UpdateChildPath = "legacy/foodplanner/api/Admin/UpdateChild";

    private const string RemoveParentFromChildPath = "/legacy/foodplanner/api/Children/RemoveParentFromChild/";

    // add a new method here when writing a new Pact test for an endpoint
    // replace the request type with the desired one. 
    public async Task<IEnumerable<Classroom>> GetAllClassroomsAsync()
    {
        var classrooms = await httpClient.GetFromJsonAsync<List<Classroom>>(GetAllClassroomsPath);
        return classrooms ?? [];
    }

    public async Task<HttpResponseMessage> UpdateUserById(int id)
    {
        HttpContent content = JsonContent.Create(new UserUpdateDTO
        {
            FirstName = "string",
            LastName = "string",
            Email = "user@example.com",
            Password = "string"
        });
        return await httpClient.PutAsync(UpdateUserByIdPath + id, content);
    }

    public async Task<UserDTO?> GetUserByIdTestAsync(int id)
    {
        UserDTO? user = await httpClient.GetFromJsonAsync<UserDTO>(GetUserByIdPath + id);
        return user;
    }

    public async Task DeleteUserByIdTestAsync(int id)
    {
        await httpClient.DeleteAsync(DeleteUserByIdPath + id);
    }

    public async Task UpdateChildTestAsync(ChildrenDTO child)
    {
        await httpClient.PutAsJsonAsync(UpdateChildPath, child);
    }
    public async Task DeleteClassroomTestAsync(int id)
    {
        await httpClient.DeleteAsync(DeleteClassroomPath + id);
    }
    
    public async Task CreateClassroomTestAsync(string classroomName)
    {
        await httpClient.PostAsync(CreateClassroomPath + classroomName, null);
    }

    public async Task<HttpStatusCode> RemoveParentFromChildAsync(int childId, int userId)
    {
        using HttpResponseMessage response = await httpClient.DeleteAsync($"{RemoveParentFromChildPath}{childId}/parents/{userId}");
        return response.StatusCode;
    }
}
