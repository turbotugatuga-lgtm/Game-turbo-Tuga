using UnityEngine;

public class ProceduralLevel : MonoBehaviour
{
    [Header("Profile")]
    public bool forest = true;
    public int length = 60;
    public GameObject coinPrefab;
    public GameObject obstaclePrefab;
    public GameObject enemyPrefab;

    void Start()
    {
        Generate();
    }

    void Generate()
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.transform.localScale = new Vector3(6,1,length/10f);
        ground.name = "Ground";

        if (forest)
        {
            for (int i=0;i<120;i++)
            {
                var t = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                t.transform.position = new Vector3(Random.Range(-25,25), 1, Random.Range(0, length*9));
                t.transform.localScale = new Vector3(0.6f, Random.Range(3f,8f), 0.6f);
                t.name = "Tree";
            }
        }
        else
        {
            for (int i=0;i<80;i++)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Cube);
                b.transform.position = new Vector3(Random.Range(-25,25), 2, Random.Range(0, length*9));
                b.transform.localScale = new Vector3(Random.Range(2f,6f), Random.Range(3f,10f), Random.Range(2f,6f));
                b.name = "Building";
            }
        }

        for (int i=0;i<80;i++)
        {
            var c = Instantiate(coinPrefab);
            c.transform.position = new Vector3(Random.Range(-20,20), 1, Random.Range(5, length*9-5));
        }

        for (int i=0;i<40;i++)
        {
            var o = Instantiate(obstaclePrefab);
            o.transform.position = new Vector3(Random.Range(-20,20), 0.5f, Random.Range(5, length*9-5));
            o.tag = "Obstacle";
        }
    }
}
