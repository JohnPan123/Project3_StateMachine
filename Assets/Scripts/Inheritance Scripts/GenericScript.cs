using UnityEngine;

public class GenericScript : MonoBehaviour
{
    private string objectName;
    public string ObjectName => objectName;

    protected virtual void Start()
    {
        objectName = gameObject.name;
    }
}
