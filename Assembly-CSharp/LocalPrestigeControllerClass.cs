using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020015D6 RID: 5590
public class LocalPrestigeControllerClass : GClass4001
{
	// Token: 0x17001B14 RID: 6932
	// (get) Token: 0x0600B0B9 RID: 45241 RVA: 0x001ED9C6 File Offset: 0x001EBBC6
	public override bool CanUpgrade
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600B0BA RID: 45242 RVA: 0x001ED9C9 File Offset: 0x001EBBC9
	public LocalPrestigeControllerClass(Profile profile, InventoryController inventoryController, QuestBookClass questBook, IBackEndSession session) : base(profile, inventoryController, session)
	{
		this.QuestBookClass = questBook;
		this.Init();
		this.Run();
	}

	// Token: 0x0600B0BB RID: 45243 RVA: 0x001ED9E8 File Offset: 0x001EBBE8
	public override QuestControllerAbstractClass<GClass3994> InitConditionsConnectorsManager()
	{
		this.Gclass4026_0 = new GClass4026(this.Profile, this.InventoryController_0, this.QuestBookClass, this.IBackEndSession);
		return this.Gclass4026_0;
	}

	// Token: 0x04008F24 RID: 36644
	[NonSerialized]
	public QuestBookClass QuestBookClass;

	// Token: 0x04008F25 RID: 36645
	[NonSerialized]
	public GClass4026 Gclass4026_0;
}
