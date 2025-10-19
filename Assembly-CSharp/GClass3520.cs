using System;
using System.Threading.Tasks;
using Comfort.Common;

// Token: 0x02001B37 RID: 6967
public class GClass3520 : GClass3519
{
	// Token: 0x0600D37D RID: 54141 RVA: 0x00203DE2 File Offset: 0x00201FE2
	public GClass3520(ushort id, TraderControllerClass controller, AbstractQuestControllerClass questController, QuestClass quest) : base(id, controller, questController, quest)
	{
	}

	// Token: 0x0600D37E RID: 54142 RVA: 0x00203DEF File Offset: 0x00201FEF
	public override Task<IResult> ExecuteAsync()
	{
		return this.AbstractQuestControllerClass.AcceptQuest(this.QuestClass, false);
	}

	// Token: 0x0600D37F RID: 54143 RVA: 0x00203E03 File Offset: 0x00202003
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1991
		{
			Operation = this,
			QuestId = this.QuestClass.Id
		};
	}

	// Token: 0x0600D380 RID: 54144 RVA: 0x00203E27 File Offset: 0x00202027
	public override void Dispose()
	{
	}
}
