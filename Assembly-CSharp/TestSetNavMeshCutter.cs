using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020001FD RID: 509
public class TestSetNavMeshCutter : MonoBehaviour
{
	// Token: 0x06000BDD RID: 3037 RVA: 0x0017D890 File Offset: 0x0017BA90
	public void DoTest()
	{
		this.DoTestAsync().HandleExceptions();
	}

	// Token: 0x06000BDE RID: 3038 RVA: 0x00296E20 File Offset: 0x00295020
	public Task DoTestAsync()
	{
		TestSetNavMeshCutter.Struct6 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.testSetNavMeshCutter_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<TestSetNavMeshCutter.Struct6>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x04000A85 RID: 2693
	public Transform From;

	// Token: 0x04000A86 RID: 2694
	public Transform To;

	// Token: 0x04000A87 RID: 2695
	public Transform CutterPlace;

	// Token: 0x04000A88 RID: 2696
	public NavMeshObstacle LastObstacle;
}
