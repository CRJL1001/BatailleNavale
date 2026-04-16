using UnityEngine;

public class TakeDammages : MonoBehaviour
{
	private BoatHealth bh;
	[SerializeField] private GameObject boom;

	private void Start()
	{
		bh = GetComponent<BoatHealth>();
	}
	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.CompareTag("Bullet"))
		{
			GameObject created = Instantiate(boom, collision.transform.position, Quaternion.identity);
			Destroy(collision.gameObject);
			bh.takeDamage();
			Destroy(created, 3f);
		}
	}
}
