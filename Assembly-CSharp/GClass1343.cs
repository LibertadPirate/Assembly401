using System;

// Token: 0x02000CE8 RID: 3304
public class GClass1343
{
	// Token: 0x0600668F RID: 26255 RVA: 0x00424320 File Offset: 0x00422520
	public GClass1343(FastAnimatorControllerClass fastAnimatorController)
	{
		this.FastAnimatorControllerClass = fastAnimatorController;
		this.Gclass1344_0 = new GClass1344[this.FastAnimatorControllerClass.LayersCount];
		for (int i = 0; i < this.FastAnimatorControllerClass.LayersCount; i++)
		{
			CurrentStateAbstractClass currentState = this.FastAnimatorControllerClass.GetLayerStateMachine(i).FindDefaultState();
			this.Gclass1344_0[i] = new GClass1344
			{
				CurrentState = currentState,
				CurrentStateAbsoluteTime = 0f
			};
		}
	}

	// Token: 0x06006690 RID: 26256 RVA: 0x001BC99A File Offset: 0x001BAB9A
	public GClass1344 GetStateInfo(int layerIndex)
	{
		return this.Gclass1344_0[layerIndex];
	}

	// Token: 0x040059E6 RID: 23014
	[NonSerialized]
	public FastAnimatorControllerClass FastAnimatorControllerClass;

	// Token: 0x040059E7 RID: 23015
	[NonSerialized]
	public GClass1344[] Gclass1344_0;
}
