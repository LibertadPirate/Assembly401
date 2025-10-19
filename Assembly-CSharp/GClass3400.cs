using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x02001A8C RID: 6796
public class GClass3400 : GInterface433, IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600CFD0 RID: 53200 RVA: 0x002008F3 File Offset: 0x001FEAF3
	public GClass3400(params GInterface433[] operationResults)
	{
		this.Ginterface433_0 = operationResults;
	}

	// Token: 0x0600CFD1 RID: 53201 RVA: 0x00200902 File Offset: 0x001FEB02
	public void RollBack()
	{
		this.Ginterface433_0.RollBack<GInterface433>();
	}

	// Token: 0x0600CFD2 RID: 53202 RVA: 0x005689EC File Offset: 0x00566BEC
	public GStruct153 Execute()
	{
		List<GInterface433> list = new List<GInterface433>();
		GInterface433[] ginterface433_ = this.Ginterface433_0;
		for (int i = 0; i < ginterface433_.Length; i++)
		{
			GStruct153 gstruct = ginterface433_[i].Execute();
			if (gstruct.Failed)
			{
				list.RollBack<GInterface433>();
				return gstruct.Error;
			}
			list.Add((GInterface433)gstruct.Value);
		}
		return new GStruct153(new GClass3400(list.ToArray()));
	}

	// Token: 0x0600CFD3 RID: 53203 RVA: 0x00568A5C File Offset: 0x00566C5C
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		GInterface433[] ginterface433_ = this.Ginterface433_0;
		for (int i = 0; i < ginterface433_.Length; i++)
		{
			ginterface433_[i].RaiseEvents(controller, status);
		}
	}

	// Token: 0x0600CFD4 RID: 53204 RVA: 0x00568A88 File Offset: 0x00566C88
	public bool CanExecute(TraderControllerClass itemController)
	{
		GInterface433[] ginterface433_ = this.Ginterface433_0;
		for (int i = 0; i < ginterface433_.Length; i++)
		{
			if (!ginterface433_[i].CanExecute(itemController))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0400A168 RID: 41320
	[NonSerialized]
	public GInterface433[] Ginterface433_0;
}
