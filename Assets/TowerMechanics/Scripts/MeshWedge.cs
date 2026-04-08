using UnityEngine;

public class MeshWedge : MonoBehaviour
{
    public enum TileType { Safe, Death, Hole }
    public TileType type;
    
    public void Setup(Mesh sharedMesh, Material mat, TileType tileType)
    {
        this.type = tileType;
        MeshFilter filter = GetComponent<MeshFilter>();
        MeshCollider col = GetComponent<MeshCollider>();
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        filter.sharedMesh = sharedMesh;
        col.sharedMesh = sharedMesh;
        if (type == TileType.Hole)
        {
            renderer.enabled = false; 
            col.enabled=false;
            gameObject.tag = "Hole";  
        }
        else
        {
            renderer.enabled = true;
            renderer.sharedMaterial = mat;
            gameObject.tag = (type == TileType.Death) ? "Death" : "Safe";
        }
    }
}