using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class RingGenerator : MonoBehaviour
{
    public TextMeshProUGUI ScoreText;
    public GameObject wedgePrefab; 
    public Transform MainCamera;
    public GameObject cylinder;
    public Material safeMaterial;
    public Material deathMaterial;
    public static int Score=0;
    public int pointsEachLayer=20;
    public float innerRadius = 0.5f; 
    public float outerRadius = 3f;
    public float height = 0.25f;
    public int totalSegments = 12; 
    public float Separation=5f;
    public int minHoles = 1;
    public int minDeath = 2;
    public int minSafe = 3;
    [Range(0f, 1f)] public float extraHoleChance = 0.1f; 
    [Range(0f, 1f)] public float extraDeathChance = 0.3f;

    private Mesh sharedWedgeMesh;
    private float toDestroy=0f;
    private int spawncount=10;
    private int nextDeathIncrease = 750;
    private int nextMinDeathIncrease = 1500;
    void Start()
    {
        Score=0;
        float wedgeAngle = 360f / totalSegments;
        sharedWedgeMesh = CreateWedgeMesh(wedgeAngle);
        for(int i=0;i<10;i++)
        {
            SpawnFullRing(-i*Separation);       
        }        
        AddScore(Score);
    }

    void SpawnFullRing(float yHeight)
    {
        GameObject layerFolder = new GameObject("Layer"+(yHeight/3*-1));
        layerFolder.transform.SetParent(this.transform);

        GameObject cyl = Instantiate(cylinder, new Vector3(0, yHeight, 0), Quaternion.identity);
        cyl.name="Cylinder"+(yHeight/3*-1);
        cyl.transform.SetParent(this.transform);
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
        if(yHeight==0&&ringLayout[3]!=MeshWedge.TileType.Hole)
        {
        ringLayout[3] = MeshWedge.TileType.Safe;
        }
        for (int i = 0; i < totalSegments; i++)
        {
            float rotationAngle = i * (360f / totalSegments);
            GameObject wedge = Instantiate(wedgePrefab, new Vector3(0, yHeight, 0), Quaternion.Euler(0, rotationAngle, 0));
            wedge.transform.SetParent(layerFolder.transform);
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

    void Update()
    {
        if(MainCamera.position.y<(Separation*-toDestroy))
        {
            Transform layer =this.transform.Find("Layer"+toDestroy);
            Transform cylin= this.transform.Find("Cylinder"+(toDestroy-1));
            if(layer!=null)
            {
                Destroy(layer.gameObject);
                Destroy(cylin.gameObject);
                SpawnFullRing(-spawncount*Separation);
                spawncount++;
                Score+=pointsEachLayer;
                AddScore(Score);
                SetDifficulty();
            }
            toDestroy++;
        }
    }
    void AddScore(int Score)
    {
        ScoreText.text=Score.ToString();
        
    }
    void SetDifficulty()
    {
        if(Score>=nextDeathIncrease&&extraDeathChance<=0.6f)
        {
            extraDeathChance+=0.025f;
            nextDeathIncrease+=750;
        }
        if(Score>=nextMinDeathIncrease&&minDeath<=6)
        {
            minDeath++;
            nextMinDeathIncrease+=1500;
        }
    }
}