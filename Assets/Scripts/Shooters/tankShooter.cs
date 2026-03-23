using UnityEngine;

public class tankShooter : Shooter
{
    public GameObject bulletPrefab;
    private PawnTank pawn;
    public float fireRate;
    private float nextShootTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pawn = GetComponent<PawnTank>();
        nextShootTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public override void Shoot()
    {
        if(Time.time >= nextShootTime)
        {
            Shoot(pawn.shootForce);
            nextShootTime = Time.time + 1/fireRate;//invert our fire rate to turn(shots/second to seconds/shot)
        }
         
    }
    public override void Shoot(float shootForce)
    {
        //instantiate the bullet at muzzleLocation and Rotation
        GameObject bulletObject = Instantiate<GameObject>(bulletPrefab, muzzleLocation.position, muzzleLocation.rotation);

        //push it forward
        Rigidbody rb = bulletObject.GetComponent<Rigidbody>();
        rb.AddForce(muzzleLocation.forward * shootForce);
    }
}
