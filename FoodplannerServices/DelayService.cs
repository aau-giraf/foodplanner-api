namespace FoodplannerModels.Interfaces.Miscellaneous;
using FoodplannerServices;

public class DelayService : IDelayService
{
    public Task Delay(int milliseconds)
    {
        return Task.Delay(milliseconds);
    }
}