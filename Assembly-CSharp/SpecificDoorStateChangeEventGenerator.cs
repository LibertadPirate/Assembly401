using System;
using EFT.Interactive;
using UnityEngine;

// Token: 0x020005BB RID: 1467
public class SpecificDoorStateChangeEventGenerator : MonoBehaviour
{
	// Token: 0x06003009 RID: 12297 RVA: 0x00196752 File Offset: 0x00194952
	public void Awake()
	{
		this._targetDoor.OnDoorStateChanged += this.method_0;
	}

	// Token: 0x0600300A RID: 12298 RVA: 0x0019676B File Offset: 0x0019496B
	public void OnDestroy()
	{
		this._targetDoor.OnDoorStateChanged -= this.method_0;
	}

	// Token: 0x0600300B RID: 12299 RVA: 0x00196784 File Offset: 0x00194984
	public void method_0(WorldInteractiveObject obj, EDoorState prevState, EDoorState nextState)
	{
		GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3550>().Invoke(obj as Door);
	}

	// Token: 0x040025FD RID: 9725
	[SerializeField]
	private Door _targetDoor;
}
