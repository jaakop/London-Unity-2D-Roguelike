
public class CellData
{
    public bool Passable;

    private ICellObject m_ContainedObject;
    public ICellObject ContainedObject => m_ContainedObject;

    public CellData(bool passable, ICellObject containedObject = null)
    {
        Passable = passable;
        SetContainedObject(containedObject);
    }

    public void SetContainedObject(ICellObject cellObject)
    {   
        m_ContainedObject = cellObject;
        if (m_ContainedObject != null)
        {
            m_ContainedObject.OnDestroyed += () => m_ContainedObject = null;
        }
    }
}
