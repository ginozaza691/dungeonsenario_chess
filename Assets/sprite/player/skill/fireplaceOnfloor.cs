using UnityEngine;

public class fireplaceOnfloor : MonoBehaviour
{
    [SerializeField] skillEffect skill1;
    [SerializeField] skillEffect1 skillEffect2;
    public string SanderName;
    public string SanderName1;
    public Transform piwpiwShootingPoint;
    public GameObject bulletPrefab;

    public float spawnDistance = 0.6f; 
    public float Yoffset;

    float lastX;
    float movedDistance;

    void Start()
    {
        if(skill1){
        SanderName = skill1.SanderName;}
        if(skillEffect2){
        SanderName1 = skillEffect2.SanderName;}
        lastX = transform.position.x;
        Yoffset = bulletPrefab.GetComponent<skillEffect>().Yoffset;
        
    }

    void Update()
    {
        float currentX = transform.position.x;

        float delta = Mathf.Abs(currentX - lastX);
        movedDistance += delta;

        if (movedDistance >= spawnDistance)
        {
            UseSkill();
            movedDistance = 0f;
        }

        lastX = currentX;
    }

    void UseSkill()
    {
        Vector3 spawnPos = new Vector3(
            piwpiwShootingPoint.position.x,
            piwpiwShootingPoint.position.y + Yoffset,
            piwpiwShootingPoint.position.z
        );

        GameObject bull = Instantiate(bulletPrefab, spawnPos, transform.rotation);
        skillEffect bulle = bull.GetComponent<skillEffect>();
        if(bulle != null)
        {
            if(SanderName != "")
            {bulle.SanderName = SanderName;}
            else
            {
                bulle.SanderName = SanderName1;
            }
        }
    }
}