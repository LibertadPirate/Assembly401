using System;
using EFT;

// Token: 0x0200016D RID: 365
public abstract class GClass200<T> : GClass177<T> where T : GClass26
{
	// Token: 0x0600091A RID: 2330 RVA: 0x0017B80B File Offset: 0x00179A0B
	public GClass200(BotOwner bot) : base(bot)
	{
		this.BotObserveDataClass = this.BotOwner_0.Memory.botObserveData;
	}

	// Token: 0x0600091B RID: 2331 RVA: 0x0017B831 File Offset: 0x00179A31
	public DoorInteractionStatus method_0(bool deavtivatingMines = true)
	{
		this.method_1(deavtivatingMines);
		return this.BotOwner_0.DoorOpener.UpdateDoorInteractionStatus();
	}

	// Token: 0x0600091C RID: 2332 RVA: 0x0017B84A File Offset: 0x00179A4A
	public void method_1(bool deavtivatingMines = true)
	{
		if (deavtivatingMines)
		{
			this.BotOwner_0.BewarePlantedMine.Update();
		}
		this.BotOwner_0.BotAvoidDangerPlaces.Update();
	}

	// Token: 0x0600091D RID: 2333 RVA: 0x0017B86F File Offset: 0x00179A6F
	public void method_2()
	{
		this.BotOwner_0.Sprint(false, true);
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.SetTargetMoveSpeed(1f);
	}

	// Token: 0x0600091E RID: 2334 RVA: 0x0017B89E File Offset: 0x00179A9E
	public void method_3()
	{
		this.BotOwner_0.Sprint(false, true);
		this.BotOwner_0.SetPose(0f);
		this.BotOwner_0.SetTargetMoveSpeed(1f);
	}

	// Token: 0x0600091F RID: 2335 RVA: 0x0017B8CD File Offset: 0x00179ACD
	public void method_4(bool anyway)
	{
		this.BotObserveDataClass = this.BotOwner_0.Memory.botObserveData;
		this.BotObserveDataClass.Update();
		if (anyway || !this.BotObserveDataClass.IsActive)
		{
			this.BotObserveDataClass.SetVector(false);
		}
	}

	// Token: 0x040007D5 RID: 2005
	public bool WithDoor = true;

	// Token: 0x040007D6 RID: 2006
	[NonSerialized]
	public BotObserveDataClass BotObserveDataClass;
}
