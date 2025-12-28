



public interface IItem
{
    public void OnInit();
    public void OnClickDown();
}

public interface ITray : IItem
{
    public bool CheckSort();
    public void NextSet();

}

public interface IFruit : IItem
{
    public int OrderLayer { get; set; }
    public void OnClickUp();
}

public interface IOrder
{
    
}