using System;
using UnityEngine;

// Token: 0x020005F6 RID: 1526
public class SimpleCharacterControllerTest : MonoBehaviour
{
	// Token: 0x060031D2 RID: 12754 RVA: 0x00337E34 File Offset: 0x00336034
	public void Awake()
	{
		this.simpleCharacterController_0 = base.gameObject.AddComponent<SimpleCharacterController>();
		this.simpleCharacterController_0.Init(this._mainCollider.transform, new Collider[]
		{
			this._mainCollider
		}, this._mainCollider, EFTHardSettings.Instance.SIMPLE_CHARACTER_CONTROLLER_FIXED_DELTA_DISTANCE, 1, 0.25f, 60f);
	}

	// Token: 0x060031D3 RID: 12755 RVA: 0x00337E98 File Offset: 0x00336098
	public void Update()
	{
		Vector3 motion = base.transform.position - this.vector3_0;
		this.simpleCharacterController_0.Move(motion, Time.deltaTime);
		base.transform.position = this.simpleCharacterController_0.GetCollider().transform.position;
		this.vector3_0 = base.transform.position;
		this.IsGrounded = this.simpleCharacterController_0.isGrounded;
	}

	// Token: 0x04002752 RID: 10066
	private SimpleCharacterController simpleCharacterController_0;

	// Token: 0x04002753 RID: 10067
	[SerializeField]
	private CapsuleCollider _mainCollider;

	// Token: 0x04002754 RID: 10068
	private Vector3 vector3_0;

	// Token: 0x04002755 RID: 10069
	public bool IsGrounded;
}
