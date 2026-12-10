namespace FoodplannerModels.Interfaces.Miscellaneous;

public class DelayService : IDelayService
{
    public Task Delay(int milliseconds)
    {
        return Task.Delay(milliseconds);
    }
}