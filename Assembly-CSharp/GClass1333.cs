using System;

// Token: 0x0200062A RID: 1578
public class GClass1333 : GClass1332<AnimatorStateDebugger, GClass1329>
{
	// Token: 0x06003545 RID: 13637 RVA: 0x0019A332 File Offset: 0x00198532
	public override GClass1329 InternalCreate(AnimatorStateDebugger behaviour, GClass1312 state)
	{
		GClass1329 gclass = base.InternalCreate(behaviour, state);
		gclass.Name = behaviour.Name;
		return gclass;
	}
}
