using UnityEngine;

[DefaultExecutionOrder(5500)]
internal sealed class LateUpdateDriver : MonoBehaviour
{
	public WeaponTools F2419;

	private void FixedUpdate()
	{
		F2419?.FixedUpdateLate();
	}

	private void Update()
	{
		F2419?.UpdateLate();
	}

	private void LateUpdate()
	{
		F2419?.LateUpdateLate();
	}
}
