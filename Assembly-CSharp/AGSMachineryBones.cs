using System;
using UnityEngine;

// Token: 0x0200074B RID: 1867
public class AGSMachineryBones : MonoBehaviour
{
	// Token: 0x170009C3 RID: 2499
	// (get) Token: 0x06003E08 RID: 15880 RVA: 0x001A0C4D File Offset: 0x0019EE4D
	public Transform Target
	{
		get
		{
			return this._target;
		}
	}

	// Token: 0x170009C4 RID: 2500
	// (get) Token: 0x06003E09 RID: 15881 RVA: 0x001A0C55 File Offset: 0x0019EE55
	public Transform Lever
	{
		get
		{
			return this._lever;
		}
	}

	// Token: 0x170009C5 RID: 2501
	// (get) Token: 0x06003E0A RID: 15882 RVA: 0x001A0C5D File Offset: 0x0019EE5D
	public Transform VerticalPart
	{
		get
		{
			return this._verticalPart;
		}
	}

	// Token: 0x170009C6 RID: 2502
	// (get) Token: 0x06003E0B RID: 15883 RVA: 0x001A0C65 File Offset: 0x0019EE65
	public Transform Scope
	{
		get
		{
			return this._scope;
		}
	}

	// Token: 0x04003280 RID: 12928
	[SerializeField]
	private Transform _target;

	// Token: 0x04003281 RID: 12929
	[SerializeField]
	private Transform _lever;

	// Token: 0x04003282 RID: 12930
	[SerializeField]
	private Transform _verticalPart;

	// Token: 0x04003283 RID: 12931
	[SerializeField]
	private Transform _scope;
}
