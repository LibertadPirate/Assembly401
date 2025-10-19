using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using Systems.Effects;
using UnityEngine;

// Token: 0x020008D6 RID: 2262
public class TestEffects : MonoBehaviour
{
	// Token: 0x06004948 RID: 18760 RVA: 0x0039E6C0 File Offset: 0x0039C8C0
	public Task Start()
	{
		TestEffects.Struct159 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.testEffects_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<TestEffects.Struct159>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06004949 RID: 18761 RVA: 0x0039E704 File Offset: 0x0039C904
	public void Update()
	{
		RaycastHit raycastHit;
		if (Input.GetMouseButtonDown(0) && Physics.Raycast(CameraClass.Instance.Camera.ScreenPointToRay(Input.mousePosition), out raycastHit))
		{
			Singleton<Effects>.Instance.TestEmit(this.ID, raycastHit.point, raycastHit.normal);
		}
	}

	// Token: 0x04003EF4 RID: 16116
	public int ID;

	// Token: 0x04003EF5 RID: 16117
	public Camera Camera;

	// Token: 0x04003EF6 RID: 16118
	public Effects Effects;

	// Token: 0x04003EF7 RID: 16119
	private LightAllocationPoolClass lightAllocationPoolClass;
}
