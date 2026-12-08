using UnityEngine;

[DefaultExecutionOrder(-5500)]
internal sealed class EarlyUpdateDriver : MonoBehaviour
{
	public WeaponTools F2418;

	private void FixedUpdate()
	{
		F2418?.FixedUpdateEarly();
	}

	private void Update()
	{
		F2418?.UpdateEarly();
	}
}
