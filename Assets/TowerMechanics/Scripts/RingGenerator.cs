using UnityEngine;
using System.Collections.Generic;

public class RingGenerator : MonoBehaviour
{
    public GameObject wedgePrefab; 
    public Material safeMaterial;
    public Material deathMaterial;
    public float innerRadius = 0.5f; 
    public float outerRadius = 3f;
    public float height = 0.25f;
    public int totalSegments = 12; 
    public int minHoles = 1;
    public int minDeath = 3;
    public int minSafe = 3;
    [Range(0f, 1f)] public float extraHoleChance = 0.1f;  // extra prob
    [Range(0f, 1f)] public float extraDeathChance = 0.3f;

    private Mesh sharedWedgeMesh;

    void Start()
    {
        float wedgeAngle = 360f / totalSegments;        
        sharedWedgeMesh = CreateWedgeMesh(wedgeAngle);
        SpawnFullRing(0f);
    }

    void SpawnFullRing(float yHeight)
    {
        List<MeshWedge.TileType> ringLayout = new List<MeshWedge.TileType>();
        for (int i = 0; i < minHoles; i++) ringLayout.Add(MeshWedge.TileType.Hole);
        for (int i = 0; i < minDeath; i++) ringLayout.Add(MeshWedge.TileType.Death);
        for (int i = 0; i < minSafe; i++) ringLayout.Add(MeshWedge.TileType.Safe);
        int remainingSlots = totalSegments - ringLayout.Count;
        for (int i = 0; i < remainingSlots; i++)
        {
            float rand = Random.value;
            if (rand < extraHoleChance) ringLayout.Add(MeshWedge.TileType.Hole); 
            else if (rand <extraDeathChance+extraHoleChance) ringLayout.Add(MeshWedge.TileType.Death); 
            else ringLayout.Add(MeshWedge.TileType.Safe); 
        }
        for (int i = 0; i < ringLayout.Count; i++)
        {
            MeshWedge.TileType temp = ringLayout[i];
            int randomIndex = Random.Range(i, ringLayout.Count);
            ringLayout[i] = ringLayout[randomIndex];
            ringLayout[randomIndex] = temp;
        }
        for (int i = 0; i < totalSegments; i++)
        {
            float rotationAngle = i * (360f / totalSegments);
            GameObject wedge = Instantiate(wedgePrefab, new Vector3(0, yHeight, 0), Quaternion.Euler(0, rotationAngle, 0));
            wedge.transform.SetParent(this.transform);
            MeshWedge.TileType type = ringLayout[i];
            Material mat = (type == MeshWedge.TileType.Death) ? deathMaterial : safeMaterial;
            wedge.GetComponent<MeshWedge>().Setup(sharedWedgeMesh, mat, type);
        }
    }

    Mesh CreateWedgeMesh(float dynamicAngle) 
    {
        Mesh mesh = new Mesh();
        mesh.name = "SharedWedge";
        Vector3[] vertices = new Vector3[8];
        float rad = dynamicAngle * Mathf.Deg2Rad;

        vertices[0] = new Vector3(innerRadius, height, 0);
        vertices[1] = new Vector3(Mathf.Cos(rad) * innerRadius, height, Mathf.Sin(rad) * innerRadius);
        vertices[2] = new Vector3(outerRadius, height, 0); 
        vertices[3] = new Vector3(Mathf.Cos(rad) * outerRadius, height, Mathf.Sin(rad) * outerRadius); 

        for (int i = 0; i < 4; i++) {
            vertices[i + 4] = new Vector3(vertices[i].x, 0, vertices[i].z);
        }
        int[] triangles = new int[] {
            0, 1, 2,  1, 3, 2,
            4, 6, 5,  5, 6, 7,
            2, 3, 6,  3, 7, 6,
            0, 4, 1,  4, 5, 1,
            0, 2, 4,  2, 6, 4,
            1, 5, 3,  5, 7, 3
        };
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals(); 
        mesh.RecalculateBounds();  
        return mesh;
    }
}