using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x0200179D RID: 6045
public class GClass2970 : GClass2963
{
	// Token: 0x0600BF27 RID: 48935 RVA: 0x001F6C30 File Offset: 0x001F4E30
	public static GClass2970 CreateInstance(GameObject gameObject, Item item, GameObject prefab)
	{
		return new GClass2970(gameObject.AddComponent<UsableItemAnimationHandsController>(), item, prefab);
	}

	// Token: 0x0600BF28 RID: 48936 RVA: 0x001F6C3F File Offset: 0x001F4E3F
	public GClass2970(BaseAnimationHandsController handsAnimationController, Item item, GameObject prefab) : base(handsAnimationController)
	{
		this.Ginterface323_0 = GClass2970.smethod_0(item);
		GInterface323 ginterface323_ = this.Ginterface323_0;
		if (ginterface323_ == null)
		{
			return;
		}
		ginterface323_.Initialize(prefab);
	}

	// Token: 0x0600BF29 RID: 48937 RVA: 0x001F6C65 File Offset: 0x001F4E65
	public override void Destroy()
	{
		this.Ginterface323_0.Disable();
		base.Destroy();
	}

	// Token: 0x0600BF2A RID: 48938 RVA: 0x001F6C78 File Offset: 0x001F4E78
	public static GInterface323 smethod_0(Item item)
	{
		if (item is RadioTransmitterItemClass)
		{
			return new GClass2972();
		}
		if (item is PortableRangeFinderItemClass)
		{
			return new GClass2973();
		}
		return null;
	}

	// Token: 0x0600BF2B RID: 48939 RVA: 0x0053902C File Offset: 0x0053722C
	public override Task Execute(ICommandMessage command)
	{
		GClass2970.Struct881 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2970_0 = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2970.Struct881>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BF2C RID: 48940 RVA: 0x00539078 File Offset: 0x00537278
	public void method_0(GClass2873 command)
	{
		GStruct337 observedUsableItemUpdatedData = new GStruct337(command.RadioTransmitterStatus);
		this.Ginterface323_0.UpdateData(observedUsableItemUpdatedData);
	}

	// Token: 0x0400980C RID: 38924
	[NonSerialized]
	public GInterface323 Ginterface323_0;
}
