using System;
using System.Collections;
using EFT.Interactive;
using UnityEngine;

// Token: 0x020005C1 RID: 1473
public class InteractiveProxy : MonoBehaviour
{
	// Token: 0x06003032 RID: 12338 RVA: 0x00332F30 File Offset: 0x00331130
	public Vector3 GetInteractionPosition(Vector3 yourPosition)
	{
		Vector3 result = base.transform.TransformPoint(this._interactionPosition);
		result.y = yourPosition.y;
		return result;
	}

	// Token: 0x06003033 RID: 12339 RVA: 0x001968EB File Offset: 0x00194AEB
	public void Start()
	{
		this.Link.OnDoorStateChanged += this.method_0;
		this.Link.DoorKeyOpenInteraction = EInteraction.DoorCardOpen;
		this.method_0(this.Link, EDoorState.Open, EDoorState.Shut);
		this.FlickerLight.enabled = false;
	}

	// Token: 0x06003034 RID: 12340 RVA: 0x0019692B File Offset: 0x00194B2B
	public void method_0(WorldInteractiveObject obj, EDoorState prevstate, EDoorState nextstate)
	{
		this.StatusLight.color = ((obj.DoorState == EDoorState.Locked) ? Color.red : ((obj.DoorState == EDoorState.Interacting) ? Color.red : Color.green));
	}

	// Token: 0x06003035 RID: 12341 RVA: 0x0019695D File Offset: 0x00194B5D
	public IEnumerator method_1()
	{
		InteractiveProxy.Class366 @class = new InteractiveProxy.Class366(0);
		@class.interactiveProxy_0 = this;
		return @class;
	}

	// Token: 0x06003036 RID: 12342 RVA: 0x0019696C File Offset: 0x00194B6C
	public void StartFlicker()
	{
		base.StartCoroutine(this.method_1());
	}

	// Token: 0x06003037 RID: 12343 RVA: 0x0019697B File Offset: 0x00194B7B
	public Vector3 GetViewDirection(Vector3 yourPosition)
	{
		return base.transform.TransformPoint(this._viewTarget);
	}

	// Token: 0x06003038 RID: 12344 RVA: 0x00332F60 File Offset: 0x00331160
	public void OnDrawGizmos()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawWireSphere(base.transform.TransformPoint(this._viewTarget), 0.05f);
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(base.transform.TransformPoint(this._interactionPosition), 0.05f);
		Gizmos.color = Color.white;
	}

	// Token: 0x06003039 RID: 12345 RVA: 0x0019698E File Offset: 0x00194B8E
	public void OnValidate()
	{
		this.Grips = base.GetComponentsInChildren<GripPose>();
		this.Handle = base.GetComponentInChildren<DoorHandle>();
	}

	// Token: 0x04002617 RID: 9751
	public WorldInteractiveObject Link;

	// Token: 0x04002618 RID: 9752
	public GripPose[] Grips;

	// Token: 0x04002619 RID: 9753
	public DoorHandle Handle;

	// Token: 0x0400261A RID: 9754
	public Light StatusLight;

	// Token: 0x0400261B RID: 9755
	public Light FlickerLight;

	// Token: 0x0400261C RID: 9756
	public AnimationCurve FlickCurve;

	// Token: 0x0400261D RID: 9757
	[SerializeField]
	private Vector3 _viewTarget;

	// Token: 0x0400261E RID: 9758
	[SerializeField]
	private Vector3 _interactionPosition;
}
