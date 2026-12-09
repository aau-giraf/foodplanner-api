namespace FoodplannerModels.Interfaces.Miscellaneous;

public interface IDelayService
{
    Task Delay(int mSec);
}