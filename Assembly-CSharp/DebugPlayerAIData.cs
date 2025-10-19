using System;
using System.Text;
using EFT;
using UnityEngine;

// Token: 0x02000801 RID: 2049
public class DebugPlayerAIData : MonoBehaviour
{
	// Token: 0x17000A62 RID: 2658
	// (get) Token: 0x06004322 RID: 17186 RVA: 0x003785F8 File Offset: 0x003767F8
	public RectTransform RectTransform
	{
		get
		{
			RectTransform result;
			if ((result = this.rectTransform_0) == null)
			{
				result = (this.rectTransform_0 = base.transform.RectTransform());
			}
			return result;
		}
	}

	// Token: 0x06004323 RID: 17187 RVA: 0x00378624 File Offset: 0x00376824
	public void UpdateData(ActorDataStruct actorData)
	{
		GStruct12 aidata = actorData.AIData;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(aidata.Nickname ?? "");
		stringBuilder.AppendLine("Power:" + aidata.PowerOfEquipment.ToString("0.0"));
		stringBuilder.AppendLine(string.Format("Place:{0}", aidata.PlaceInfoId));
		stringBuilder.AppendLine("Shot:" + aidata.shotNameWeapon);
		stringBuilder.AppendLine("Hash:" + aidata.hashName);
		stringBuilder.AppendLine("CurOp:" + aidata.currentOpName);
		this.IsInTree.SetBool(aidata.IsInTree);
		this.IsAggressor.SetBool(aidata.IsAggressor);
		if (!aidata.IsAI && actorData.PlayerOwner.iPlayer.Side == EPlayerSide.Savage)
		{
			this.BossNoAttack.SetBool(aidata.BossNoAttack);
		}
		else
		{
			this.BossNoAttack.SetBool(false);
		}
		this.CanBeFreeKilled.SetBool(aidata.CanBeFreeKilled);
		this.IsPursuitable.SetBool(aidata.IsPursuitable);
		this.ScavAttacker.SetBool(aidata.ScavAttacker);
		this.IsAxe.SetBool(aidata.IsAxe);
		this.TextPanel.UpdateText(stringBuilder.ToString());
		this.RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, this.IconsPanel.rect.height + this.TextPanel.RectTransform.rect.height);
	}

	// Token: 0x040036EF RID: 14063
	public RectTransform IconsPanel;

	// Token: 0x040036F0 RID: 14064
	public DebugTextPanelWithManualLayout TextPanel;

	// Token: 0x040036F1 RID: 14065
	public BotInfoIcon IsInTree;

	// Token: 0x040036F2 RID: 14066
	public BotInfoIcon IsAggressor;

	// Token: 0x040036F3 RID: 14067
	public BotInfoIcon BossNoAttack;

	// Token: 0x040036F4 RID: 14068
	public BotInfoIcon CanBeFreeKilled;

	// Token: 0x040036F5 RID: 14069
	public BotInfoIcon IsPursuitable;

	// Token: 0x040036F6 RID: 14070
	public BotInfoIcon ScavAttacker;

	// Token: 0x040036F7 RID: 14071
	public BotInfoIcon IsAxe;

	// Token: 0x040036F8 RID: 14072
	private RectTransform rectTransform_0;
}
