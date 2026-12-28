namespace TamagotchiProject.Exceptions;

public class NotEnoughMoneyException : GameException
{
    public int Price { get;  }
    public int Money { get;  }

    public NotEnoughMoneyException(int price, int money) : base(
        $"Masz za mało pieniędzy: potrzebijesz {price} a masz {money}")
    {
        Price = price;
        Money = money;
    }
}